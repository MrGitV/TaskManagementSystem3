using Microsoft.UI.Xaml.Data;
using System;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Converts DateTime to a formatted string for display.
    public partial class DateTimeFormatConverter : IValueConverter
    {
        // Converts DateTime to "yyyy-MM-dd" format.
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value is DateTime dt ? dt.ToString("yyyy-MM-dd") : string.Empty;
        }

        // Not needed for one-way binding.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
