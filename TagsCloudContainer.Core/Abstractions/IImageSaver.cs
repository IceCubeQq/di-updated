using System.Drawing;

namespace TagsCloudContainer.Abstractions;

public interface IImageSaver
{
    void Save(Bitmap bitmap, string path);
}