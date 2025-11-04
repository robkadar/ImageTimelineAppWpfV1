using CommunityToolkit.Mvvm.ComponentModel;
using ImageTimelineApp.Models;
using ImageTimelineApp.Services;
using System.Windows.Media.Animation;

namespace ImageTimelineApp.ViewModels
{
    public sealed partial class TimelineViewModel : ObservableObject
    {
        private readonly MainViewModel _main;
        private readonly ITimelineService _timeline;

        public TimelineViewModel(MainViewModel main, ITimelineService timeline)
        {
            _main = main;
            _timeline = timeline;
        }

        public IReadOnlyList<ImageItem> Items => _main.Items;
        public TimelineViewport Viewport => _main.Viewport;

        public IEnumerable<(double x, string label)> Ticks =>
            _main.Items.Count == 0 ? [] :
            _timeline.BuildTicks(_main.Items, Viewport.Scale, Viewport.ViewWidth, Viewport.Offset);
        //_main._timeline.BuildTicks(_main.Items, Viewport.Scale, Viewport.ViewWidth, Viewport.Offset);
        //_main.TimelineService.BuildTicks(_main.Items, Viewport.Scale, Viewport.ViewWidth, Viewport.Offset);
    }
}
