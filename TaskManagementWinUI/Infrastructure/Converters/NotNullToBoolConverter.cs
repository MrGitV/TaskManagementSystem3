using Microsoft.UI.Xaml.Data;
using System;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Converts an object reference to a boolean (true if not null, false if null).
    public partial class NotNullToBoolConverter : IValueConverter
    {
        // Converts a null/non-null object to a boolean.
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value != null;
        }

        // Converting back is not supported.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}