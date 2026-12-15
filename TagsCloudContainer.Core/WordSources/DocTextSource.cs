using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer.Core.WordSources;

public class DocTextSource : ITextSource
{
    public IEnumerable<string> GetLines(string path)
    {
        using var wordDocument = WordprocessingDocument.Open(path, false);
        var body = wordDocument.MainDocumentPart?.Document.Body;

        if (body == null)
            yield break;

        foreach (var paragraph in body.Descendants<Paragraph>())
        {
            yield return paragraph.InnerText;
        }
    }
}