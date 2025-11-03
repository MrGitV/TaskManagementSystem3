using Microsoft.UI.Xaml.Data;
using System;
using TaskManagementWinUI.DTOs;
using TaskManagementWinUI.Infrastructure.Localization;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Converts a TaskStatus enum to its localized string representation.
    public partial class TaskStatusToStringConverter : IValueConverter
    {
        // Converts a TaskStatus enum to a localized string.
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is TaskStatus status)
            {
                return TranslationSource.Instance[$"Status_{status}"] ?? status.ToString();
            }
            return string.Empty;
        }

        // Converting from a string back to a TaskStatus is not supported.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}