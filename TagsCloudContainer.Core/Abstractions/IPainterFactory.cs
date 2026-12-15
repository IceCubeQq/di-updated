namespace TagsCloudContainer.Core.Abstractions;

public interface IPainterFactory
{
    IPainter GetPainter(string painterType, string? color = null);
}