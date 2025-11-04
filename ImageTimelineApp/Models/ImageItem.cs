using System.IO;
using System.Windows.Media.Imaging;

namespace ImageTimelineApp.Models
{
    public sealed class ImageItem
    {
        public string FilePath { get; }
        public DateTime Timestamp { get; }
        public string FileName => Path.GetFileName(FilePath);
        public double Position { get; set; } // logical X position (units = seconds or scaled units)
        public BitmapSource? Thumbnail { get; set; }

        public ImageItem(string path, DateTime timestamp)
        {
            FilePath = path;
            Timestamp = timestamp;
        }
    }
}
