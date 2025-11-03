using Microsoft.UI;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;
using TaskManagementWinUI.DTOs;

namespace TaskManagementWinUI.Infrastructure.Converters
{
    // Converts a TaskStatus enum to a specific color Brush for the UI.
    public partial class TaskStatusToBrushConverter : IValueConverter
    {
        // Converts a TaskStatus value to a corresponding Brush.
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is TaskStatus status)
            {
                return status switch
                {
                    TaskStatus.InProgress => new SolidColorBrush(Colors.CornflowerBlue),
                    TaskStatus.AwaitingReview => new SolidColorBrush(Colors.Orange),
                    TaskStatus.NeedsWork => new SolidColorBrush(Colors.IndianRed),
                    TaskStatus.Completed => new SolidColorBrush(Colors.SeaGreen),
                    _ => new SolidColorBrush(Colors.Gray),
                };
            }
            return new SolidColorBrush(Colors.Gray);
        }

        // Converting back from a Brush to a TaskStatus is not supported.
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}