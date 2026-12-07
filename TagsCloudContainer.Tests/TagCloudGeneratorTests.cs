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

using Color = System.Drawing.Color;
using Font = System.Drawing.Font;

namespace TagsCloudContainer.Tests;

[TestFixture]
public class TagCloudGeneratorTests
{
    [Test]
    public void Generate_ShouldReturnBitmapOfCorrectSize()
    {
        var mockSource = new Mock<IWordSource>();
        mockSource.Setup(x => x.GetWords(It.IsAny<string>()))
            .Returns(new[] { "apple", "banana", "apple", "cherry" });

        var mockPainter = new Mock<IPainter>();
        mockPainter.Setup(x => x.GetColor(It.IsAny<int>(), It.IsAny<int>()))
            .Returns(Color.Black);

        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var filters = new List<IWordFilter> { new StopWordFilter() };

        var generator = new TagCloudGenerator(
            mockSource.Object, filters, mockPainter.Object, layouter);

        var bitmap = generator.Generate("dummy", 800, 600, new Font("Arial", 12));

        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(800));
        Assert.That(bitmap.Height, Is.EqualTo(600));

        bitmap.Dispose();
    }

    [Test]
    public void Generate_ShouldNormalizeWordsToLowerCase()
    {
        var mockSource = new Mock<IWordSource>();
        mockSource.Setup(x => x.GetWords(It.IsAny<string>()))
            .Returns(new[] { "Apple", "apple", "APPLE" });

        var mockPainter = new Mock<IPainter>();
        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var filters = new List<IWordFilter>();

        var generator = new TagCloudGenerator(
            mockSource.Object, filters, mockPainter.Object, layouter);

        var bitmap = generator.Generate("dummy", 800, 600, new Font("Arial", 12));

        mockPainter.Verify(x => x.GetColor(It.IsAny<int>(), It.IsAny<int>()), Times.Once);

        bitmap.Dispose();
    }

    [Test]
    public void Generate_ShouldThrowException_WhenNoValidWordsFound()
    {
        var mockSource = new Mock<IWordSource>();
        mockSource.Setup(x => x.GetWords(It.IsAny<string>()))
            .Returns(new[] { "и", "в", "на" });

        var mockPainter = new Mock<IPainter>();
        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var filters = new List<IWordFilter> { new StopWordFilter() };

        var generator = new TagCloudGenerator(
            mockSource.Object, filters, mockPainter.Object, layouter);

        Assert.Throws<InvalidOperationException>(() =>
            generator.Generate("dummy", 800, 600, new Font("Arial", 12)));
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
    public void TxtWordSource_ShouldReadLines()
    {
        var tempFile = Path.GetTempFileName();
        File.WriteAllLines(tempFile, new[] { "apple", "banana" });

        var source = new TxtWordSource();
        var words = source.GetWords(tempFile).ToList();

        Assert.That(words, Has.Count.EqualTo(2));
        Assert.That(words, Does.Contain("apple"));
        Assert.That(words, Does.Contain("banana"));

        File.Delete(tempFile);
    }

    [Test]
    public void DocxWordSource_ShouldReadWordsFromParagraphs()
    {
        var tempFile = Path.GetTempFileName() + ".docx";

        using (var wordDocument = WordprocessingDocument.Create(tempFile, WordprocessingDocumentType.Document))
        {
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = new Document(
                new Body(
                    new Paragraph(new Run(new Text("hello world"))),
                    new Paragraph(new Run(new Text("docx file")))
                )
            );
        }

        var source = new DocxWordSource();
        var words = source.GetWords(tempFile).ToList();

        Assert.That(words, Has.Count.EqualTo(4));
        Assert.That(words, Does.Contain("hello"));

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
        var container = ContainerConfig.Configure(800, 600, "random", null);
        using var scope = container.BeginLifetimeScope();

        Assert.DoesNotThrow(() =>
        {
            var wordSource = scope.ResolveNamed<IWordSource>("txt");

            var generator = scope.Resolve<TagCloudGenerator>(new Autofac.Core.ResolvedParameter(
                (pi, ctx) => pi.ParameterType == typeof(IWordSource),
                (pi, ctx) => wordSource),
                new Autofac.Core.ResolvedParameter(
                    (pi, ctx) => pi.ParameterType == typeof(IPainter),
                    (pi, ctx) => ctx.ResolveNamed<IPainter>("random"))
            );

            Assert.That(generator, Is.Not.Null);
            Assert.That(scope.Resolve<IImageSaver>(), Is.Not.Null);
        });
    }

    [Test]
    public void Container_ShouldResolveSolidPainter_WhenColorIsSpecified()
    {
        var container = ContainerConfig.Configure(800, 600, "random", "Red");
        using var scope = container.BeginLifetimeScope();
        var painter = scope.ResolveNamed<IPainter>("solid");

        var color = painter.GetColor(1, 1);
        Assert.That(color, Is.EqualTo(Color.FromName("Red")));
    }
}