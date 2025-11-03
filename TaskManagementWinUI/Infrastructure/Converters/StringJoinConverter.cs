using Microsoft.UI.Xaml.Data;
using System;
using System.Collections.Generic;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Converts a collection of strings into a single comma-separated string.
    public partial class StringJoinConverter : IValueConverter
    {
        // Joins a list of strings with a comma and space.
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is IEnumerable<string> strings)
            {
                return string.Join(", ", strings);
            }
            return string.Empty;
        }

        // Converting back is not supported.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}