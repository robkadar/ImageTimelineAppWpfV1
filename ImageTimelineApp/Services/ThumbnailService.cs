using ImageTimelineApp.Models;
using System.IO;
using System.Windows.Media.Imaging;

namespace ImageTimelineApp.Services
{
    public sealed class ThumbnailService : IThumbnailService
    {
        public async Task<BitmapSource?> CreateThumbnailAsync(ImageItem item, int maxSize, CancellationToken ct)
        {
            return await Task.Run(() =>
            {
                ct.ThrowIfCancellationRequested();

                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(item.FilePath);
                bmp.DecodePixelWidth = maxSize;
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
                bmp.EndInit();
                bmp.Freeze(); // critical for cross-thread use

                return bmp;
            }, ct);
        }
    }
}
