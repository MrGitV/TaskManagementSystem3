using Microsoft.UI.Dispatching;
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using TaskManagementWinUI.Resources;

namespace TaskManagementWinUI.Infrastructure.Localization
{
    // A singleton class that provides localized strings and notifies the UI of culture changes.
    public sealed partial class TranslationSource : INotifyPropertyChanged
    {
        private static readonly TranslationSource _instance = new();
        private ResourceManager? _resourceManager;
        private CultureInfo _currentCulture;
        private readonly DispatcherQueue _dispatcherQueue = DispatcherQueue.GetForCurrentThread();


        // Gets the singleton instance of the TranslationSource.
        public static TranslationSource Instance => _instance;

        // Occurs when a property value changes.
        public event PropertyChangedEventHandler? PropertyChanged;

        // Private constructor for the singleton pattern.
        private TranslationSource()
        {
            _currentCulture = CultureInfo.CurrentUICulture;
            UpdateResourceManager();
        }

        // Indexer to get a localized string for a given key.
        public string this[string key]
        {
            get => _resourceManager?.GetString(key, _currentCulture) ?? key;
        }

        // Gets or sets the current culture for localization.
        public CultureInfo CurrentCulture
        {
            get => _currentCulture;
            set
            {
                if (_currentCulture != value)
                {
                    _currentCulture = value;
                    UpdateResourceManager();

                    CultureInfo.DefaultThreadCurrentCulture = value;
                    CultureInfo.DefaultThreadCurrentUICulture = value;

                    OnPropertyChanged(string.Empty);
                }
            }
        }

        // Updates the ResourceManager based on the current culture.
        private void UpdateResourceManager()
        {
            _resourceManager = _currentCulture.TwoLetterISOLanguageName switch
            {
                "ru" => Ru.ResourceManager,
                _ => En.ResourceManager,
            };
        }

        // Raises the PropertyChanged event on the UI thread.
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            _dispatcherQueue.TryEnqueue(() =>
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            });
        }
    }
}