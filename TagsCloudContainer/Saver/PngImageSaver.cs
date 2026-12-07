using System.Drawing;
using System.Drawing.Imaging;
using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.Saver;

public class PngImageSaver : IImageSaver
{
    public void Save(Bitmap bitmap, string path)
    {
        bitmap.Save(path, ImageFormat.Png);
    }
}