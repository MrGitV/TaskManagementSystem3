using Microsoft.UI.Xaml.Data;
using System;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Converts an integer value to a boolean.
    public partial class IntToBoolConverter : IValueConverter
    {
        // Converts an integer to a boolean (true if > 0).
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value is int i && i > 0;
        }

        // Converting back is not supported.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}