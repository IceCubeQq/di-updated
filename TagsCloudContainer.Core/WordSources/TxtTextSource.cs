using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer.Core.WordSources;

public class TxtTextSource : ITextSource
{
    public IEnumerable<string> GetLines(string path)
    {
        return File.ReadLines(path);
    }
}