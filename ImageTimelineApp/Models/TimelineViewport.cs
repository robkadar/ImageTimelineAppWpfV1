namespace ImageTimelineApp.Models
{
    public sealed class TimelineViewport
    {
        public double Scale { get; set; } = 1.0; // pixels per second or unit
        public double Offset { get; set; } = 0.0; // logical offset (pan)
        public double ViewWidth { get; set; } = 1000.0; // pixels
        public double CenterLogical => Offset + (ViewWidth / (2.0 * Scale));
    }
}
