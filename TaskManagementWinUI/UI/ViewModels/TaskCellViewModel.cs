using System;
using TaskManagementWinUI.DTOs;

namespace TaskManagementWinUI.UI.ViewModels
{
    // ViewModel for a single task cell displayed in the calendar.
    public partial class TaskCellViewModel(TaskDto task) : ViewModelBase
    {
        public TaskDto TaskData { get; } = task ?? throw new ArgumentNullException(nameof(task));
        public string Title => TaskData.Title ?? string.Empty;
        public TaskStatus Status => TaskData.Status;
        private bool IsOverdue => TaskData.DueDate.Date < DateTime.Today.Date && TaskData.Status != TaskStatus.Completed;

        // Determines the icon symbol based on task status using Segoe MDL2 Assets font glyphs.
        public string IconSymbol => IsOverdue ? "\uE783" : Status switch
        {
            TaskStatus.Completed => "\uE73E",
            TaskStatus.AwaitingReview => "\uE783",
            TaskStatus.NeedsWork => "\uE945",
            _ => ""
        };

        // Determines the background color of the task cell.
        public string BackgroundColor => Status switch
        {
            TaskStatus.Completed => "Green",
            _ when IsOverdue => "Red",
            _ => "CornflowerBlue"
        };
    }
}