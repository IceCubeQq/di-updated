using System.Drawing;
using TagsCloudContainer.Abstractions;
using TagsCloudVisualization;

namespace TagsCloudContainer;

public class TagCloudGenerator
{
    private const int MaxWordsCount = 100;
    private const int FontSizeMultiplier = 50;

    private readonly IWordSource wordSource;
    private readonly IEnumerable<IWordFilter> filters;
    private readonly IPainter painter;
    private readonly ICircularCloudLayouter layouter;

    public TagCloudGenerator(
        IWordSource wordSource,
        IEnumerable<IWordFilter> filters,
        IPainter painter,
        ICircularCloudLayouter layouter)
    {
        this.wordSource = wordSource;
        this.filters = filters;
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
        var words = wordSource.GetWords(inputPath)
            .Select(w => w.ToLowerInvariant())
            .Where(w => filters.All(f => f.IsValid(w)))
            .ToList();

        return words.GroupBy(w => w)
            .ToDictionary(g => g.Key, g => g.Count())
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