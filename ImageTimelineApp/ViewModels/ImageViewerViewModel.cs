using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Media.Imaging;

namespace ImageTimelineApp.ViewModels
{
    public sealed partial class ImageViewerViewModel : ObservableObject
    {
        private readonly MainViewModel _main;

        [ObservableProperty] private BitmapImage? image;
        [ObservableProperty] private bool hasImage;

        public ImageViewerViewModel(MainViewModel main) => _main = main;

        public void SetImage(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                Image = null;
                HasImage = false;
                return;
            }

            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.UriSource = new Uri(path);
            bmp.CacheOption = BitmapCacheOption.OnDemand;
            bmp.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bmp.EndInit();
            bmp.Freeze();

            Image = bmp;
            HasImage = true;
        }
    }
}
