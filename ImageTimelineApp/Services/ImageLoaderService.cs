using ImageTimelineApp.Models;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;
using System.IO;

namespace ImageTimelineApp.Services
{
    public sealed class ImageLoaderService : IImageLoaderService
    {
        private static readonly string[] Extensions = [".jpg", ".jpeg", ".JPG", ".JPEG"];
        public async Task<IReadOnlyList<ImageItem>> LoadFromFolderAsync(string folder, CancellationToken ct)
        {
            return await Task.Run(() =>
            {
                var files = System.IO.Directory.EnumerateFiles(folder)
                    .Where(p => Extensions.Contains(Path.GetExtension(p)))
                    .ToList();

                var items = new List<ImageItem>(files.Count);
                foreach (var path in files)
                {
                    ct.ThrowIfCancellationRequested();
                    var timestamp = GetTimestamp(path) ?? File.GetCreationTime(path);
                    items.Add(new ImageItem(path, timestamp));
                }

                if (items.Count > 0)
                {
                    var min = items.Min(i => i.Timestamp);
                    foreach (var i in items)
                    {
                        i.Position = (i.Timestamp - min).TotalSeconds;
                    }
                }

                return items.OrderBy(i => i.Timestamp).ToList();
            }, ct);
        }

        private static DateTime? GetTimestamp(string path)
        {
            try
            {
                var directories = ImageMetadataReader.ReadMetadata(path);
                var subIfd = directories.OfType<ExifSubIfdDirectory>().FirstOrDefault();
                var date = subIfd?.GetDateTime(ExifDirectoryBase.TagDateTimeOriginal)
                           ?? subIfd?.GetDateTime(ExifDirectoryBase.TagDateTimeDigitized);
                return date;
            }
            catch
            {
                return null;
            }
        }
    }
}
