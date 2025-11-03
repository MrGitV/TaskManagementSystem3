using System;
using System.Collections.Generic;
using TaskManagementWinUI.DTOs;

namespace TaskManagementWinUI.UI.ViewModels
{
    // A wrapper for the TaskDto model to be used in views, supporting data binding notifications.
    public partial class TaskViewModel : ViewModelBase
    {
        private readonly TaskDto _task;

        // Gets the view model for the user assigned to the task.
        public UserViewModel? AssignedToUser { get; }

        // Initializes a new instance of the TaskViewModel class with a TaskDto.
        public TaskViewModel(TaskDto task)
        {
            _task = task;
            if (task.AssignedToUser != null)
            {
                AssignedToUser = new UserViewModel(task.AssignedToUser);
            }
        }

        // Provides access to the underlying DTO.
        public TaskDto TaskData => _task;

        public int Id => _task.Id;
        public string? Title => _task.Title;
        public string? Description => _task.Description;
        public DateTime DueDate => _task.DueDate;
        public TaskStatus Status => _task.Status;
        public List<string> Tags => _task.Tags;
    }
}