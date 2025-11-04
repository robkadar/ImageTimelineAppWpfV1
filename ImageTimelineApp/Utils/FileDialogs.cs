using Ookii.Dialogs.Wpf;

namespace ImageTimelineApp.Utils
{
    public static class FileDialogs
    {
        public static string? OpenFolder()
        {
            var dialog = new VistaFolderBrowserDialog
            {
                Description = "Select image folder",
                UseDescriptionForTitle = true, // shows description as window title on Vista+
                ShowNewFolderButton = false
            };

            return dialog.ShowDialog() == true ? dialog.SelectedPath : null;
        }
    }
}
