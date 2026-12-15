namespace TagsCloudContainer.Core.Abstractions;

public interface ITextSource
{
    IEnumerable<string> GetLines(string path);
}