using System.Drawing;

namespace TagsCloudContainer.Core;

public sealed record GeneratorSettings
{
    public string? Color { get; init; } = null;
    public required string TextSource { get; init; }
    public required string PainterType { get; init; }
    public required Point TagCloudCenter { get; init; }
}