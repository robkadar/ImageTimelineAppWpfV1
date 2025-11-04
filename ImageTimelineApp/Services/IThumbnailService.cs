using ImageTimelineApp.Models;
using System.Windows.Media.Imaging;

namespace ImageTimelineApp.Services
{
    public interface IThumbnailService
    {
        Task<BitmapSource?> CreateThumbnailAsync(ImageItem item, int maxSize, CancellationToken ct);
    }
}
