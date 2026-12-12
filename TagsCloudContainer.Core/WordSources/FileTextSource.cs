using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.WordSources;

public class FileTextSource : ITextSource
{
    private readonly string path;

    public FileTextSource(string path)
    {
        this.path = path;
    }

    public IEnumerable<string> GetLines()
    {
        if (path.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
        {
            using var wordDocument = WordprocessingDocument.Open(path, false);
            var body = wordDocument.MainDocumentPart?.Document.Body;

            if (body == null) yield break;

            foreach (var paragraph in body.Descendants<Paragraph>())
            {
                yield return paragraph.InnerText;
            }
        }
        else
        {
            foreach (var line in File.ReadLines(path))
            {
                yield return line;
            }
        }
    }
}