using System.Drawing;
using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.Painters;

public class SolidColorPainter : IPainter
{
    private readonly Color color;

    public SolidColorPainter(Color color)
    {
        this.color = color;
    }

    public Color GetColor(int frequency, int maxFrequency) => color;
}