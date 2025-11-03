using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Converts a string to a Visibility value (Visible if not empty, Collapsed if empty).
    public partial class StringToVisibilityConverter : IValueConverter
    {
        // Converts a string to Visibility.
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return string.IsNullOrEmpty(value as string) ? Visibility.Collapsed : Visibility.Visible;
        }

        // Converting back is not supported.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}