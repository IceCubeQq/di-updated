namespace TagsCloudContainer.Abstractions;

public interface ITextSource
{
    IEnumerable<string> GetLines();
}