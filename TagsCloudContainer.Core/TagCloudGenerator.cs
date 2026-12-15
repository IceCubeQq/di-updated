using System.Drawing;
using TagsCloudContainer.Core.Abstractions;
using TagsCloudVisualization;

namespace TagsCloudContainer;

public class TagCloudGenerator
{
    private const int MaxWordsCount = 100;
    private const int FontSizeMultiplier = 50;

    private readonly ITextSource textSource;
    private readonly IWordsSplitter wordsSplitter;
    private readonly IEnumerable<IWordsPreprocessor> preprocessors;
    private readonly IPainter painter;
    private readonly ICircularCloudLayouter layouter;

    public TagCloudGenerator(
        ITextSource textSource,
        IWordsSplitter wordsSplitter,
        IEnumerable<IWordsPreprocessor> preprocessors,
        IPainter painter,
        ICircularCloudLayouter layouter)
    {
        this.textSource = textSource;
        this.wordsSplitter = wordsSplitter;
        this.preprocessors = preprocessors;
        this.painter = painter;
        this.layouter = layouter;
    }

    public Bitmap Generate(string inputPath, int width, int height, Font font)
    {
        var frequency = CalculateFrequencies(inputPath);

        if (frequency.Count == 0)
            throw new InvalidOperationException("No valid words found in the source");

        return DrawCloud(frequency, width, height, font);
    }

    private Dictionary<string, int> CalculateFrequencies(string inputPath)
    {
        var lines = textSource.GetLines(inputPath);
        var words = wordsSplitter.Split(lines);

        foreach (var preprocessor in preprocessors)
        {
            words = preprocessor.Prepare(words);
        }

        var frequencies = new Dictionary<string, int>();
        foreach (var word in words)
        {
            frequencies[word] = frequencies.GetValueOrDefault(word) + 1;
        }

        var top = new Dictionary<string, int>();
        foreach (var pair in frequencies.OrderByDescending(x => x.Value).Take(MaxWordsCount))
        {
            top[pair.Key] = pair.Value;
        }

        return top;
    }

    private Bitmap DrawCloud(Dictionary<string, int> frequency, int width, int height, Font font)
    {
        var maxFrequency = frequency.Values.Max();

        var bitmap = new Bitmap(width, height);
        using var graphics = Graphics.FromImage(bitmap);

        graphics.Clear(Color.White);
        graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

        foreach (var (word, count) in frequency)
        {
            var fontSize = font.Size + (count * FontSizeMultiplier / maxFrequency);
            using var wordFont = new Font(font.FontFamily, fontSize, font.Style);

            var size = graphics.MeasureString(word, wordFont);
            var rectangleSize = new Size((int)Math.Ceiling(size.Width), (int)Math.Ceiling(size.Height));

            var rectangle = layouter.PutNextRectangle(rectangleSize);

            var color = painter.GetColor(count, maxFrequency);
            using var brush = new SolidBrush(color);
            graphics.DrawString(word, wordFont, brush, rectangle.X, rectangle.Y);
        }

        return bitmap;
    }
}