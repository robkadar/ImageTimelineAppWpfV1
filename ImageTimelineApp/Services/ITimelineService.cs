using ImageTimelineApp.Models;

namespace ImageTimelineApp.Services
{
    public interface ITimelineService
    {
        IEnumerable<(double position, string label)> BuildTicks(IReadOnlyList<ImageItem> items, double scale, double viewWidth, double offset);
    }
}
