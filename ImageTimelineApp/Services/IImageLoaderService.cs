using ImageTimelineApp.Models;

namespace ImageTimelineApp.Services
{
    public interface IImageLoaderService
    {
        Task<IReadOnlyList<ImageItem>> LoadFromFolderAsync(string folder, CancellationToken ct);
    }
}
