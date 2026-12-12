namespace TagsCloudContainer.Abstractions;

public interface IWordsSplitter
{
    IEnumerable<string> Split(IEnumerable<string> lines);
}