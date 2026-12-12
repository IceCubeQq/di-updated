using System.Drawing;
using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.Painters;

public class RandomColorPainter : IPainter
{
    public Color GetColor(int frequency, int maxFrequency)
    {
        return Color.FromArgb(
            Random.Shared.Next(256),
            Random.Shared.Next(256),
            Random.Shared.Next(256));
    }
}