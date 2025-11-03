using Microsoft.UI.Xaml.Data;
using System;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Inverts a boolean value.
    public partial class InverseBoolConverter : IValueConverter
    {
        // Converts a boolean to its opposite value.
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value is bool boolValue && !boolValue;
        }

        // Converts an inverted boolean back to its original value.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            return value is bool boolValue && !boolValue;
        }
    }
}