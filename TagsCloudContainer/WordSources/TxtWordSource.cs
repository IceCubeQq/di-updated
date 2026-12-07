using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.WordSources;

public class TxtWordSource : IWordSource
{
    public IEnumerable<string> GetWords(string path)
    {
        return File.ReadLines(path);
    }
}