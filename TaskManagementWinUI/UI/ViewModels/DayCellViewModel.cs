using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using TaskManagementWinUI.DTOs;
using Windows.UI;

namespace TaskManagementWinUI.UI.ViewModels
{
    // Represents a single day cell in the calendar view.
    public partial class DayCellViewModel : ViewModelBase
    {
        private bool _isHovered;
        public DateTime Date { get; }
        public bool IsEmpty { get; }
        public ObservableCollection<TaskCellViewModel> Tasks { get; }
        public bool IsHovered { get => _isHovered; set => SetProperty(ref _isHovered, value, nameof(BackgroundColor)); }

        public string DayNumber => IsEmpty ? "" : Date.Day.ToString();
        public bool IsToday => !IsEmpty && Date.Date == DateTime.Today;
        public ObservableCollection<TaskCellViewModel> DisplayTasks { get; }

        // Gets the background color for the day cell, highlighting today and hover state.
        public SolidColorBrush BackgroundColor
        {
            get
            {
                if (!IsEmpty && IsHovered) return new SolidColorBrush(Color.FromArgb(255, 220, 220, 220));
                if (IsEmpty) return new SolidColorBrush(Color.FromArgb(255, 240, 240, 240));
                if (IsToday) return new SolidColorBrush(Colors.LightBlue);
                return new SolidColorBrush(Colors.White);
            }
        }

        // Gets the foreground color for the day number, highlighting weekends.
        public SolidColorBrush ForegroundColor
        {
            get
            {
                if (Date.DayOfWeek == DayOfWeek.Saturday || Date.DayOfWeek == DayOfWeek.Sunday)
                {
                    return new SolidColorBrush(Colors.Red);
                }
                return new SolidColorBrush(Colors.Black);
            }
        }

        // Initializes an empty day cell.
        public DayCellViewModel()
        {
            IsEmpty = true;
            Tasks = [];
            DisplayTasks = [];
        }

        // Initializes a day cell for a specific date with its list of tasks.
        public DayCellViewModel(DateTime date, List<TaskDto> tasks)
        {
            Date = date;
            IsEmpty = false;
            var sortedTasks = tasks.OrderBy(t => t.DueDate).Select(t => new TaskCellViewModel(t));
            Tasks = new ObservableCollection<TaskCellViewModel>(sortedTasks);
            DisplayTasks = new ObservableCollection<TaskCellViewModel>(Tasks.Take(3));
        }
    }
}