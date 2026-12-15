using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer.Core.WordSources;

public class FileTextSource : ITextSource
{
    private readonly Dictionary<string, ITextSource> sources;

    public FileTextSource(DocTextSource docSource, TxtTextSource txtSource)
    {
        sources = new Dictionary<string, ITextSource>(StringComparer.OrdinalIgnoreCase)
        {
            ["docx"] = docSource,
            ["doc"] = docSource,
            ["txt"] = txtSource,
        };
    }

    public IEnumerable<string> GetLines(string path)
    {
        var extension = Path.GetExtension(path).TrimStart('.');

        if (sources.TryGetValue(extension, out var source))
            return source.GetLines(path);

        throw new NotSupportedException($"File format '.{extension}' is not supported");
    }
}