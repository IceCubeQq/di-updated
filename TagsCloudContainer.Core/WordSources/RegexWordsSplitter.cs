using System.Text.RegularExpressions;
using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.WordSources;

public class RegexWordsSplitter : IWordsSplitter
{
    private static readonly Regex WordRegex = new(@"[а-яА-Яa-zA-Z0-9]+", RegexOptions.Compiled);

    public IEnumerable<string> Split(IEnumerable<string> lines)
    {
        foreach (var line in lines)
        {
            foreach (Match match in WordRegex.Matches(line))
            {
                yield return match.Value;
            }
        }
    }
}