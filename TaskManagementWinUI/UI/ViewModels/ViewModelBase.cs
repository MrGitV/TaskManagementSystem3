using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TaskManagementWinUI.Infrastructure.Localization;

namespace TaskManagementWinUI.UI.ViewModels
{
    // A base class for ViewModels that implements INotifyPropertyChanged.
    public abstract partial class ViewModelBase : INotifyPropertyChanged
    {
        public static TranslationSource TranslationSource => TranslationSource.Instance;
        public event PropertyChangedEventHandler? PropertyChanged;

        // Sets a property's backing field and raises the PropertyChanged event if the value has changed.
        protected bool SetProperty<T>(ref T backingField, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingField, value)) return false;
            backingField = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        // Raises the PropertyChanged event to update the UI.
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}