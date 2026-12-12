using Autofac;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Moq;
using System.Drawing;
using TagsCloudContainer.Abstractions;
using TagsCloudContainer.Filters;
using TagsCloudContainer.Painters;
using TagsCloudContainer.Saver;
using TagsCloudContainer.WordSources;
using TagsCloudVisualization;
using TagsCloudContainer.Core;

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
        mockTextSource.Setup(x => x.GetLines()).Returns(new[] { "apple banana apple cherry" });

        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        mockPainter.Setup(x => x.GetColor(It.IsAny<int>(), It.IsAny<int>()))
            .Returns(Color.Black);

        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var filters = new List<IWordFilter> { new StopWordFilter() };

        var generator = new TagCloudGenerator(
            mockTextSource.Object, splitter, filters, mockPainter.Object, layouter);

        var bitmap = generator.Generate(800, 600, new Font("Arial", 12));

        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(800));
        Assert.That(bitmap.Height, Is.EqualTo(600));

        bitmap.Dispose();
    }

    [Test]
    public void Generate_ShouldNormalizeWordsToLowerCase()
    {
        var mockTextSource = new Mock<ITextSource>();
        mockTextSource.Setup(x => x.GetLines()).Returns(new[] { "Apple apple APPLE" });

        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var filters = new List<IWordFilter>();

        var generator = new TagCloudGenerator(
            mockTextSource.Object, splitter, filters, mockPainter.Object, layouter);

        var bitmap = generator.Generate(800, 600, new Font("Arial", 12));

        mockPainter.Verify(x => x.GetColor(It.IsAny<int>(), It.IsAny<int>()), Times.Once);

        bitmap.Dispose();
    }

    [Test]
    public void Generate_ShouldThrowException_WhenNoValidWordsFound()
    {
        var mockTextSource = new Mock<ITextSource>();
        mockTextSource.Setup(x => x.GetLines()).Returns(new[] { "и в на" });

        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var filters = new List<IWordFilter> { new StopWordFilter() };

        var generator = new TagCloudGenerator(
            mockTextSource.Object, splitter, filters, mockPainter.Object, layouter);

        Assert.Throws<InvalidOperationException>(() =>
            generator.Generate(800, 600, new Font("Arial", 12)));
    }

    [TestCase("и")]
    [TestCase("в")]
    [TestCase("на")]
    [TestCase("но")]
    [TestCase("он")]
    [TestCase("я")]
    public void StopWordFilter_ShouldReturnFalse_ForStopWords(string word)
    {
        var filter = new StopWordFilter();
        Assert.That(filter.IsValid(word), Is.False, $"Word '{word}' should be filtered out.");
    }

    [TestCase("программирование")]
    [TestCase("код")]
    [TestCase("данные")]
    public void StopWordFilter_ShouldReturnTrue_ForNormalWords(string word)
    {
        var filter = new StopWordFilter();
        Assert.That(filter.IsValid(word), Is.True, $"Word '{word}' should be valid.");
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

        var source = new FileTextSource(tempFile);
        var lines = source.GetLines().ToList();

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

        var source = new FileTextSource(tempFile);
        var lines = source.GetLines().ToList();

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
        var builder = new ContainerBuilder();
        builder.RegisterCoreDependencies();
        var container = builder.Build();
        using var scope = container.BeginLifetimeScope();

        var textSource = new FileTextSource("dummy.txt");
        var layouter = new CircularCloudLayouter(new Point(400, 300));

        Assert.DoesNotThrow(() =>
        {
            var painterFactory = scope.Resolve<IPainterFactory>();
            var selectedPainter = painterFactory.GetPainter("random");

            var generator = scope.Resolve<TagCloudGenerator>(
                new Autofac.Core.ResolvedParameter(
                    (pi, ctx) => pi.ParameterType == typeof(ITextSource),
                    (pi, ctx) => textSource),
                new Autofac.Core.ResolvedParameter(
                    (pi, ctx) => pi.ParameterType == typeof(ICircularCloudLayouter),
                    (pi, ctx) => layouter),
                new Autofac.Core.ResolvedParameter(
                    (pi, ctx) => pi.ParameterType == typeof(IPainter),
                    (pi, ctx) => selectedPainter)
            );

            Assert.That(generator, Is.Not.Null);
            Assert.That(scope.Resolve<IImageSaver>(), Is.Not.Null);
        });
    }

    [Test]
    public void Container_ShouldResolveGenerator_WithSolidPainter()
    {
        var builder = new ContainerBuilder();
        builder.RegisterCoreDependencies();
        var container = builder.Build();
        using var scope = container.BeginLifetimeScope();

        var textSource = new FileTextSource("dummy.txt");
        var layouter = new CircularCloudLayouter(new Point(400, 300));

        var solidPainter = new SolidColorPainter(Color.Red);

        Assert.DoesNotThrow(() =>
        {
            var generator = scope.Resolve<TagCloudGenerator>(
                new Autofac.Core.ResolvedParameter(
                    (pi, ctx) => pi.ParameterType == typeof(ITextSource),
                    (pi, ctx) => textSource),
                new Autofac.Core.ResolvedParameter(
                    (pi, ctx) => pi.ParameterType == typeof(ICircularCloudLayouter),
                    (pi, ctx) => layouter),
                new Autofac.Core.ResolvedParameter(
                    (pi, ctx) => pi.ParameterType == typeof(IPainter),
                    (pi, ctx) => solidPainter)
            );

            Assert.That(generator, Is.Not.Null);

            var color = solidPainter.GetColor(1, 1);
            Assert.That(color, Is.EqualTo(Color.Red));
        });
    }
}