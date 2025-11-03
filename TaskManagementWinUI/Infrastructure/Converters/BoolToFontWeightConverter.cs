using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Data;
using System;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Converts a boolean value to a FontWeight (e.g., Bold or Normal).
    public partial class BoolToFontWeightConverter : IValueConverter
    {
        // Converts a boolean to a FontWeight.
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return (value is bool boolValue && boolValue) ? FontWeights.Bold : FontWeights.Normal;
        }

        // Converting back from a FontWeight to a boolean is not supported.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}