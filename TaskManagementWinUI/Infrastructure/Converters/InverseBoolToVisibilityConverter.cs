using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Converts a boolean value to an inverted UI Visibility state.
    public partial class InverseBoolToVisibilityConverter : IValueConverter
    {
        // Converts a boolean to an inverted Visibility value.
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value is bool boolValue && !boolValue
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // Converting back is not supported.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}