using System.Drawing;
using System.Drawing.Imaging;
using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer.Core.Saver;

public class PngImageSaver : IImageSaver
{
    public void Save(Bitmap bitmap, string path)
    {
        var directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            throw new DirectoryNotFoundException(
                $"Cannot save image. Directory '{directory}' does not exist");
        }

        bitmap.Save(path, ImageFormat.Png);
    }
}