using System.Drawing;
using TagsCloudContainer.Core.Abstractions;
using TagsCloudContainer.Core.Painters;

namespace TagsCloudContainer.Core.Factories;

public class PainterFactory : IPainterFactory
{
    private readonly IEnumerable<IPainter> painters;

    public PainterFactory(IEnumerable<IPainter> painters)
    {
        this.painters = painters;
    }

    public IPainter GetPainter(string painterType, string? color = null)
    {
        if (!string.IsNullOrEmpty(color))
        {
            var parsedColor = Color.FromName(color);
            return new SolidColorPainter(parsedColor);
        }

        var painter = painters.FirstOrDefault(p =>
            p.Name.Equals(painterType, StringComparison.OrdinalIgnoreCase));

        if (painter == null)
            throw new ArgumentException($"Unknown painter type: {painterType}");

        return painter;
    }
}