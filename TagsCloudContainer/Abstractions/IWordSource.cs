namespace TagsCloudContainer.Abstractions;

public interface IWordSource
{
    IEnumerable<string> GetWords(string path);
}