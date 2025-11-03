using Microsoft.UI.Xaml;
using System.ComponentModel;
using TaskManagementWinUI.Infrastructure.Localization;

namespace TaskManagementWinUI
{
    public sealed partial class MainWindow : Window
    {
        private readonly Microsoft.UI.Windowing.AppWindow _appWindow;
        private const int MinWindowWidth = 700;
        private const int MinWindowHeight = 500;

        // Initializes the main application window.
        public MainWindow()
        {
            InitializeComponent();

            UpdateTitle();
            TranslationSource.Instance.PropertyChanged += OnLanguageChanged;
            Closed += (sender, args) =>
            {
                TranslationSource.Instance.PropertyChanged -= OnLanguageChanged;
            };

            // Set window size and position.
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
            _appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
            _appWindow.Resize(new Windows.Graphics.SizeInt32 { Width = 1200, Height = 800 });
            _appWindow.Changed += AppWindow_Changed;
        }

        private void AppWindow_Changed(Microsoft.UI.Windowing.AppWindow sender, Microsoft.UI.Windowing.AppWindowChangedEventArgs args)
        {
            if (args.DidSizeChange)
            {
                var currentSize = sender.Size;
                bool needsResize = false;
                int newWidth = currentSize.Width;
                int newHeight = currentSize.Height;

                if (currentSize.Width < MinWindowWidth)
                {
                    newWidth = MinWindowWidth;
                    needsResize = true;
                }
                if (currentSize.Height < MinWindowHeight)
                {
                    newHeight = MinWindowHeight;
                    needsResize = true;
                }

                if (needsResize)
                {
                    sender.Resize(new Windows.Graphics.SizeInt32 { Width = newWidth, Height = newHeight });
                }
            }
        }

        // Handles the language changed event to update the title.
        private void OnLanguageChanged(object? sender, PropertyChangedEventArgs e)
        {
            DispatcherQueue.TryEnqueue(UpdateTitle);
        }

        // Updates the window title from the localization source.
        private void UpdateTitle()
        {
            Title = TranslationSource.Instance["AppTitle"];
        }
    }
}