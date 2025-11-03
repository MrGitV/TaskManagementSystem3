using Microsoft.UI.Xaml.Data;
using System;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Converts between DateTime and TimeSpan for TimePicker binding.
    public partial class DateTimeToTimeSpanConverter : IValueConverter
    {
        // Converts a DateTime's time of day to a TimeSpan.
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is DateTime dateTime)
            {
                return dateTime.TimeOfDay;
            }
            return TimeSpan.Zero;
        }

        // Converts a TimeSpan back to a DateTime, preserving the original date.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            if (value is TimeSpan timeSpan && parameter is DateTime originalDateTime)
            {
                return originalDateTime.Date + timeSpan;
            }
            if (value is TimeSpan ts)
            {
                return DateTime.Today + ts;
            }
            return DateTime.Now;
        }
    }
}