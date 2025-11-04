using ImageTimelineApp.Models;

namespace ImageTimelineApp.Services
{
    public sealed class TimelineService : ITimelineService
    {
        public IEnumerable<(double position, string label)> BuildTicks(IReadOnlyList<ImageItem> items, double scale, double viewWidth, double offset)
        {
            if (items.Count == 0) yield break;

            // choose tick spacing dynamically based on view scale
            var logicalWidth = viewWidth / scale; // seconds
            var spacing = ChooseSpacing(logicalWidth); // seconds between ticks

            var minPos = items.Min(i => i.Position);
            var maxPos = items.Max(i => i.Position);

            // Start tick at offset rounded down to spacing
            var start = Math.Floor(offset / spacing) * spacing;
            var end = offset + logicalWidth;

            for (double t = start; t <= end; t += spacing)
            {
                if (t < minPos || t > maxPos) continue;
                var x = (t - offset) * scale; // pixel
                yield return (x, FormatLabel(items[0].Timestamp.AddSeconds(t - minPos)));
            }
        }

        private static double ChooseSpacing(double logicalWidth)
        {
            // Choose from {1s, 5s, 10s, 30s, 60s, 5m, 10m, 30m, 1h}
            double[] options = [1, 5, 10, 30, 60, 300, 600, 1800, 3600];
            foreach (var o in options)
            {
                if (logicalWidth / o <= 12) return o;
            }
            return 3600;
        }

        private static string FormatLabel(DateTime dt)
            => dt.ToString(dt.Date == DateTime.Today ? "HH:mm:ss" : "MM-dd HH:mm");
    }
}
