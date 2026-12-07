using TagsCloudContainer.Abstractions;

public interface IPainterFactory
{
    IPainter GetPainter(string type);
}