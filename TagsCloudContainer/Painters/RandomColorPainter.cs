using System.Drawing;
using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.Painters;

public class RandomColorPainter : IPainter
{
    private readonly Random random = new();

    public Color GetColor(int frequency, int maxFrequency)
    {
        return Color.FromArgb(
            random.Next(256),
            random.Next(256),
            random.Next(256));
    }
}