using DocumentFormat.OpenXml.Packaging;
using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.WordSources;

public class DocxWordSource : IWordSource
{
    public IEnumerable<string> GetWords(string path)
    {
        using var wordDocument = WordprocessingDocument.Open(path, false);
        var body = wordDocument.MainDocumentPart?.Document.Body;
        if (body == null) yield break;

        foreach (var paragraph in body.Descendants<DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
        {
            foreach (var word in paragraph.InnerText.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
            {
                yield return word;
            }
        }
    }
}