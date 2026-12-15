using Autofac;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Moq;
using System.Drawing;
using TagsCloudContainer.Core;
using TagsCloudContainer.Core.Painters;
using TagsCloudContainer.Core.Abstractions;
using TagsCloudContainer.Core.Preprocessors;
using TagsCloudContainer.Core.Saver;
using TagsCloudContainer.Core.WordSources;
using TagsCloudVisualization;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;

namespace TagsCloudContainer.Tests;

[TestFixture]
public class TagCloudGeneratorTests
{
    [Test]
    public void Generate_ShouldReturnBitmapOfCorrectSize()
    {
        var mockTextSource = new Mock<ITextSource>();
        mockTextSource.Setup(x => x.GetLines(It.IsAny<string>())).Returns(new[] { "apple banana apple cherry" });

        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        mockPainter.Setup(x => x.GetColor(It.IsAny<int>(), It.IsAny<int>()))
            .Returns(Color.Black);

        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var preprocessors = new List<IWordsPreprocessor>
        {
            new LowerCasePreprocessor(),
            new StopWordPreprocessor()
        };

        var generator = new TagCloudGenerator(
            mockTextSource.Object, splitter, preprocessors, mockPainter.Object, layouter);

        var bitmap = generator.Generate("dummy.txt", 800, 600, new Font("Arial", 12));

        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(800));
        Assert.That(bitmap.Height, Is.EqualTo(600));

        bitmap.Dispose();
    }

    [Test]
    public void Generate_ShouldNormalizeWordsToLowerCase()
    {
        var mockTextSource = new Mock<ITextSource>();
        mockTextSource.Setup(x => x.GetLines(It.IsAny<string>())).Returns(new[] { "Apple apple APPLE" });

        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var preprocessors = new List<IWordsPreprocessor> { new LowerCasePreprocessor() };

        var generator = new TagCloudGenerator(
            mockTextSource.Object, splitter, preprocessors, mockPainter.Object, layouter);

        var bitmap = generator.Generate("dummy.txt", 800, 600, new Font("Arial", 12));

        mockPainter.Verify(x => x.GetColor(It.IsAny<int>(), It.IsAny<int>()), Times.Once);

        bitmap.Dispose();
    }

    [Test]
    public void Generate_ShouldThrowException_WhenNoValidWordsFound()
    {
        var mockTextSource = new Mock<ITextSource>();
        mockTextSource.Setup(x => x.GetLines(It.IsAny<string>())).Returns(new[] { "и в на" });

        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var preprocessors = new List<IWordsPreprocessor>
        {
            new LowerCasePreprocessor(),
            new StopWordPreprocessor()
        };

        var generator = new TagCloudGenerator(
            mockTextSource.Object, splitter, preprocessors, mockPainter.Object, layouter);

        Assert.Throws<InvalidOperationException>(() =>
            generator.Generate("dummy.txt", 800, 600, new Font("Arial", 12)));
    }

    [TestCase("и")]
    [TestCase("в")]
    [TestCase("на")]
    [TestCase("но")]
    [TestCase("он")]
    [TestCase("я")]
    public void StopWordPreprocessor_ShouldRemoveStopWords(string word)
    {
        var preprocessor = new StopWordPreprocessor();
        var result = preprocessor.Prepare(new[] { word }).ToList();

        Assert.That(result, Is.Empty, $"Word '{word}' should be filtered out");
    }

    [TestCase("программирование")]
    [TestCase("код")]
    [TestCase("данные")]
    public void StopWordPreprocessor_ShouldKeepNormalWords(string word)
    {
        var preprocessor = new StopWordPreprocessor();
        var result = preprocessor.Prepare(new[] { word }).ToList();

        Assert.That(result, Does.Contain(word), $"Word '{word}' should not be filtered out.");
    }

    [Test]
    public void SolidColorPainter_ShouldAlwaysReturnSameColor()
    {
        var color = Color.Red;
        var painter = new SolidColorPainter(color);

        var color1 = painter.GetColor(1, 10);
        var color2 = painter.GetColor(10, 10);

        Assert.That(color1, Is.EqualTo(color));
        Assert.That(color2, Is.EqualTo(color));
    }

    [Test]
    public void GradientColorPainter_ShouldReturnDifferentColors_ForDifferentFrequencies()
    {
        var painter = new GradientColorPainter();
        var rareColor = painter.GetColor(1, 10);
        var frequentColor = painter.GetColor(10, 10);
        Assert.That(rareColor, Is.Not.EqualTo(frequentColor));
    }

    [Test]
    public void FileTextSource_ShouldReadTxtFile()
    {
        var tempFile = Path.GetTempFileName() + ".txt";
        File.WriteAllText(tempFile, "apple banana");

        var txtSource = new TxtTextSource();
        var source = new FileTextSource(new DocTextSource(), txtSource);
        var lines = source.GetLines(tempFile).ToList();

        Assert.That(lines, Has.Count.EqualTo(1));
        Assert.That(lines[0], Is.EqualTo("apple banana"));

        File.Delete(tempFile);
    }

    [Test]
    public void FileTextSource_ShouldReadDocxFile()
    {
        var tempFile = Path.GetTempFileName() + ".docx";

        using (var wordDocument = WordprocessingDocument.Create(tempFile, WordprocessingDocumentType.Document))
        {
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = new Document(
                new Body(
                    new Paragraph(new Run(new Text("hello world")))
                )
            );
        }

        var source = new FileTextSource(new DocTextSource(), new TxtTextSource());
        var lines = source.GetLines(tempFile).ToList();

        Assert.That(lines, Has.Count.EqualTo(1));
        Assert.That(lines[0], Is.EqualTo("hello world"));

        File.Delete(tempFile);
    }

    [Test]
    public void PngImageSaver_ShouldSaveBitmapToFile()
    {
        var saver = new PngImageSaver();
        var tempFile = Path.GetTempFileName() + ".png";
        using var bitmap = new Bitmap(100, 100);

        saver.Save(bitmap, tempFile);

        Assert.That(File.Exists(tempFile), Is.True, "File should be created.");

        var fileInfo = new FileInfo(tempFile);
        Assert.That(fileInfo.Length, Is.GreaterThan(0), "File should not be empty.");

        File.Delete(tempFile);
    }

    [Test]
    public void Container_ShouldResolveGeneratorWithAllDependencies()
    {
        var settings = new GeneratorSettings
        {
            TextSource = "dummy.txt",
            PainterType = "random",
            Color = null,
            TagCloudCenter = new Point(400, 300)
        };

        var builder = new ContainerBuilder();
        builder.RegisterCoreDependencies(settings);
        var container = builder.Build();
        using var scope = container.BeginLifetimeScope();

        Assert.DoesNotThrow(() =>
        {
            var generator = scope.Resolve<TagCloudGenerator>();
            Assert.That(generator, Is.Not.Null);
            Assert.That(scope.Resolve<IImageSaver>(), Is.Not.Null);
        });
    }

    [Test]
    public void Container_ShouldResolveGenerator_WithSolidPainter()
    {
        var settings = new GeneratorSettings
        {
            TextSource = "dummy.txt",
            PainterType = "random",
            Color = "Red",
            TagCloudCenter = new Point(400, 300)
        };

        var builder = new ContainerBuilder();
        builder.RegisterCoreDependencies(settings);
        var container = builder.Build();
        using var scope = container.BeginLifetimeScope();

        var painterFactory = scope.Resolve<IPainterFactory>();
        var painter = painterFactory.GetPainter(settings.PainterType, settings.Color);
        var color = painter.GetColor(1, 1);

        Assert.DoesNotThrow(() =>
        {
            var generator = scope.Resolve<TagCloudGenerator>();
            Assert.That(generator, Is.Not.Null);
        });

        Assert.That(color, Is.EqualTo(Color.Red));
    }
}