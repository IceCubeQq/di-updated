using System.Drawing;

namespace TagsCloudContainer.Abstractions;

public interface IPainter
{
    Color GetColor(int frequency, int maxFrequency);
}