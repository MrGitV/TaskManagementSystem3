using Microsoft.UI;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;
using System.Reflection;
using Windows.UI;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Converts a string representing a color name into a Brush object.
    public partial class StringToBrushConverter : IValueConverter
    {
        // Converts a color name string to a Brush.
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is not string colorName || string.IsNullOrEmpty(colorName))
            {
                return new SolidColorBrush(Colors.Transparent);
            }

            try
            {
                var colorProperty = typeof(Colors).GetProperty(colorName, BindingFlags.Static | BindingFlags.Public);
                if (colorProperty != null)
                {
                    object? colorValue = colorProperty.GetValue(null);
                    if (colorValue is Color color)
                    {
                        return new SolidColorBrush(color);
                    }
                }
            }
            catch
            {
                return new SolidColorBrush(Colors.Black);
            }

            return new SolidColorBrush(Colors.Black);
        }

        // Converting back is not supported.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}