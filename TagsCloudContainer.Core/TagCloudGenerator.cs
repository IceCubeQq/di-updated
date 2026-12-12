using System.Drawing;
using TagsCloudContainer.Abstractions;
using TagsCloudVisualization;

namespace TagsCloudContainer;

public class TagCloudGenerator
{
    private const int MaxWordsCount = 100;
    private const int FontSizeMultiplier = 50;

    private readonly ITextSource textSource;
    private readonly IWordsSplitter wordsSplitter;
    private readonly IEnumerable<IWordFilter> filters;
    private readonly IPainter painter;
    private readonly ICircularCloudLayouter layouter;

    public TagCloudGenerator(
        ITextSource textSource,
        IWordsSplitter wordsSplitter,
        IEnumerable<IWordFilter> filters,
        IPainter painter,
        ICircularCloudLayouter layouter)
    {
        this.textSource = textSource;
        this.wordsSplitter = wordsSplitter;
        this.filters = filters;
        this.painter = painter;
        this.layouter = layouter;
    }

    public Bitmap Generate(int width, int height, Font font)
    {
        var frequency = CalculateFrequencies();

        if (frequency.Count == 0)
            throw new InvalidOperationException("No valid words found in the source");

        return DrawCloud(frequency, width, height, font);
    }

    private Dictionary<string, int> CalculateFrequencies()
    {
        var lines = textSource.GetLines();
        var frequencies = new Dictionary<string, int>();

        foreach (var word in wordsSplitter.Split(lines))
        {
            var normalizedWord = word.ToLowerInvariant();

            if (!filters.All(f => f.IsValid(normalizedWord)))
                continue;

            frequencies[normalizedWord] = frequencies.GetValueOrDefault(normalizedWord) + 1;
        }

        return frequencies
            .OrderByDescending(x => x.Value)
            .Take(MaxWordsCount)
            .ToDictionary(x => x.Key, x => x.Value);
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