using ImageTimelineApp.Models;
using ImageTimelineApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ImageTimelineApp.Views.Controls
{
    /// <summary>
    /// Interaction logic for TimelineControl.xaml
    /// </summary>
    public partial class TimelineControl : UserControl
    {
        private bool _isPanning;
        private Point _last;
        private MainViewModel? M => DataContext as MainViewModel;

        public TimelineControl()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            SizeChanged += OnSizeChanged;
            CompositionTarget.Rendering += OnRender;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (M is null) return;
            M.Viewport.ViewWidth = ActualWidth;
        }

        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (M is null) return;
            M.Viewport.ViewWidth = e.NewSize.Width;
        }

        private void OnRender(object? sender, EventArgs e)
        {
            if (M is null) return;
            Redraw();
        }

        private void Redraw()
        {
            if (M is null) return;
            var g = new DrawingGroup();

            // background
            using (var dc = g.Open())
            {
                dc.DrawRectangle((Brush)FindResource("Brush.SurfaceLow"), null, new Rect(0, 0, PART_Canvas.ActualWidth, PART_Canvas.ActualHeight));

                // ticks
                var tickPen = new Pen((Brush)FindResource("Brush.OnSurfaceLow"), 1);
                foreach (var (x, label) in M.TimelineVM.Ticks)
                {
                    dc.DrawLine(tickPen, new Point(x, 0), new Point(x, 20));
                    var ft = new FormattedText(label,
                        System.Globalization.CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight,
                        new Typeface("Segoe UI"), 10, (Brush)FindResource("Brush.OnSurfaceLow"),
                        VisualTreeHelper.GetDpi(this).PixelsPerDip);
                    dc.DrawText(ft, new Point(x + 4, 2));
                }

                // items
                foreach (var item in M.Items)
                {
                    var x = (item.Position - M.Viewport.Offset) * M.Viewport.Scale;
                    if (x < -100 || x > PART_Canvas.ActualWidth + 100) continue;

                    var y = 50.0;
                    dc.DrawEllipse(Brushes.SteelBlue, null, new Point(x, y), 4, 4);

                    // hover thumbnail via tooltip is handled by invisible button overlays:
                    var rect = new Rect(x - 8, y - 8, 16, 16);
                    // draw filename
                    var ft = new FormattedText(item.FileName,
                        System.Globalization.CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight,
                        new Typeface("Segoe UI"), 9, Brushes.Gray,
                        VisualTreeHelper.GetDpi(this).PixelsPerDip);
                    dc.DrawText(ft, new Point(x + 6, y - 8));
                }

                // center indicator
                var centerX = PART_Canvas.ActualWidth / 2.0;
                var centerPen = new Pen(Brushes.Orange, 2);
                dc.DrawLine(centerPen, new Point(centerX, 0), new Point(centerX, PART_Canvas.ActualHeight));
            }

            var drawingImage = new DrawingImage(g);
            drawingImage.Freeze();

            // Use Image to display the drawing
            PART_Canvas.Children.Clear();
            var image = new Image { Source = drawingImage, Stretch = Stretch.None, Width = PART_Canvas.ActualWidth, Height = PART_Canvas.ActualHeight };
            PART_Canvas.Children.Add(image);

            // interactive overlays (thumbnail tooltip + click to center)
            foreach (var item in M.Items)
            {
                var x = (item.Position - M.Viewport.Offset) * M.Viewport.Scale;
                if (x < -100 || x > PART_Canvas.ActualWidth + 100) continue;

                var b = new Button
                {
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    ToolTip = BuildThumbnailTooltip(item),
                    Width = 24,
                    Height = 24
                };
                Canvas.SetLeft(b, x - 12);
                Canvas.SetTop(b, 50 - 12);
                b.Click += (_, __) => M.CenterOn(item);
                PART_Canvas.Children.Add(b);
            }
        }

        private object? BuildThumbnailTooltip(ImageItem item)
        {
            if (item.Thumbnail is null) return item.FileName;

            var img = new Image
            {
                Source = item.Thumbnail,
                Width = 128,
                Height = 128
            };
            var stack = new StackPanel();
            stack.Children.Add(img);
            stack.Children.Add(new TextBlock { Text = $"{item.FileName}\n{item.Timestamp:g}", Margin = new Thickness(4, 2, 4, 0) });
            return new Border
            {
                Background = Brushes.White,
                BorderBrush = Brushes.DarkGray,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(6),
                Child = stack
            };
        }

        private static BitmapImage LoadBytes(byte[] bytes)
        {
            var bmp = new BitmapImage();
            using var ms = new System.IO.MemoryStream(bytes);
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.StreamSource = ms;
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }

        private void OnMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (M is null) return;
            M.ZoomCommand.Execute(e.Delta > 0 ? 1 : -1);
        }

        private void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            _isPanning = true;
            _last = e.GetPosition(this);
            CaptureMouse();
        }

        private void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            _isPanning = false;
            ReleaseMouseCapture();
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isPanning || M is null) return;
            var p = e.GetPosition(this);
            var dx = p.X - _last.X;
            _last = p;
            M.PanCommand.Execute(dx);
        }
    }
}
