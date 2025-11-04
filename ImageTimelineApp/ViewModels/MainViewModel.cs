using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ImageTimelineApp.Models;
using ImageTimelineApp.Services;
using ImageTimelineApp.Utils;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using XmpCore.Impl;

namespace ImageTimelineApp.ViewModels
{
    public sealed partial class MainViewModel : ObservableObject
    {
        private readonly IImageLoaderService _loader;
        private readonly IThumbnailService _thumbs;
        private readonly ITimelineService _timeline;
        private readonly DebounceDispatcher _debounce = new(200);

        private CancellationTokenSource? _cts;

        [ObservableProperty] private ObservableCollection<ImageItem> items = new();
        [ObservableProperty] private TimelineViewport viewport = new();
        [ObservableProperty] private ImageItem? currentItem;
        [ObservableProperty] private bool isBusy;
        [ObservableProperty] private bool isPlaying;
        [ObservableProperty] private double playSpeed = 1.0; // seconds per second

        public TimelineViewModel TimelineVM { get; }
        public ImageViewerViewModel ViewerVM { get; }
        public ITimelineService TimelineService => _timeline;

        public MainViewModel(IImageLoaderService loader, IThumbnailService thumbs, ITimelineService timeline)
        {
            _loader = loader;
            _thumbs = thumbs;
            _timeline = timeline;

            TimelineVM = new TimelineViewModel(this, timeline);
            ViewerVM = new ImageViewerViewModel(this);
        }

        [RelayCommand]
        private async Task OpenFolderAsync()
        {
            var path = Utils.FileDialogs.OpenFolder();
            if (string.IsNullOrWhiteSpace(path)) return;

            _cts?.Cancel();
            _cts = new CancellationTokenSource();

            IsBusy = true;
            Items.Clear();

            var list = await _loader.LoadFromFolderAsync(path, _cts.Token);
            foreach (var i in list) Items.Add(i);

            // generate thumbnails in background
            _ = Task.Run(async () =>
            {
                foreach (var item in Items)
                {
                    if (item.Thumbnail is not null) continue;
                    try
                    {
                        item.Thumbnail = await _thumbs.CreateThumbnailAsync(item, 128, _cts.Token);
                    }
                    catch { /* ignore */ }
                }
            });

            // reset viewport
            var totalSeconds = Items.Count > 0 ? Items.Last().Position - Items.First().Position : 0.0;
            Viewport = new TimelineViewport { Scale = totalSeconds <= 0 ? 200 : 800 / totalSeconds, Offset = Items.FirstOrDefault()?.Position ?? 0, ViewWidth = 800 };

            UpdateCurrentByCenter();
            IsBusy = false;
        }

        [RelayCommand]
        private void Zoom(double delta)
        {
            // delta > 0 zoom in; < 0 zoom out
            var prevScale = Viewport.Scale;
            var factor = delta > 0 ? 1.1 : 0.9;
            var newScale = System.Math.Clamp(prevScale * factor, 0.05, 20.0);

            // keep center stable
            var center = Viewport.CenterLogical;
            Viewport.Scale = newScale;
            Viewport.Offset = center - Viewport.ViewWidth / (2.0 * Viewport.Scale);

            _debounce.Invoke(UpdateCurrentByCenter);
            OnPropertyChanged(nameof(Viewport));
        }

        [RelayCommand]
        private void Pan(double dxPixels)
        {
            Viewport.Offset += dxPixels / Viewport.Scale;
            _debounce.Invoke(UpdateCurrentByCenter);
            OnPropertyChanged(nameof(Viewport));
        }

        [RelayCommand]
        private void JumpToNext()
        {
            if (Items.Count == 0 || CurrentItem is null) return;
            var idx = Items.IndexOf(CurrentItem);
            if (idx < Items.Count - 1) CenterOn(Items[idx + 1]);
        }

        [RelayCommand]
        private void JumpToPrevious()
        {
            if (Items.Count == 0 || CurrentItem is null) return;
            var idx = Items.IndexOf(CurrentItem);
            if (idx > 0) CenterOn(Items[idx - 1]);
        }

        [RelayCommand]
        private void TogglePlay()
        {
            IsPlaying = !IsPlaying;
            if (IsPlaying) _ = PlayLoopAsync();
        }

        private async Task PlayLoopAsync()
        {
            var token = (_cts = new CancellationTokenSource()).Token;
            try
            {
                while (IsPlaying && !token.IsCancellationRequested)
                {
                    Pan(16); // ~16 px per tick
                    await Task.Delay(33, token); // ~30 FPS
                }
            }
            catch { /* ignore */ }
        }

        public void UpdateCurrentByCenter()
        {
            if (Items.Count == 0) { CurrentItem = null; return; }
            var center = Viewport.CenterLogical;
            CurrentItem = Items.OrderBy(i => System.Math.Abs(i.Position - center)).FirstOrDefault();
            ViewerVM.SetImage(CurrentItem?.FilePath);
        }

        public void CenterOn(ImageItem item)
        {
            var logicalCenter = item.Position;
            Viewport.Offset = logicalCenter - Viewport.ViewWidth / (2.0 * Viewport.Scale);
            OnPropertyChanged(nameof(Viewport));
            UpdateCurrentByCenter();
        }
    }
}
