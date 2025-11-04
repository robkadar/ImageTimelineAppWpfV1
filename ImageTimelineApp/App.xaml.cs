using ImageTimelineApp.Services;
using ImageTimelineApp.ViewModels;
using ImageTimelineApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace ImageTimelineApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public new static App Current => (App)Application.Current;
        public IServiceProvider Services { get; private set; } = default!;

        protected override void OnStartup(StartupEventArgs e)
        {
            var sc = new ServiceCollection();

            sc.AddSingleton<IImageLoaderService, ImageLoaderService>();
            sc.AddSingleton<IThumbnailService, ThumbnailService>();
            sc.AddSingleton<ITimelineService, TimelineService>();

            sc.AddSingleton<MainViewModel>();
            sc.AddSingleton<MainWindow>();

            Services = sc.BuildServiceProvider();

            var main = Services.GetRequiredService<MainWindow>();
            main.DataContext = Services.GetRequiredService<MainViewModel>();
            main.Show();

            base.OnStartup(e);
        }
    }

}
