using System.Drawing;

namespace TagsCloudContainer.Core.Abstractions;

public interface IImageSaver
{
    void Save(Bitmap bitmap, string path);
}