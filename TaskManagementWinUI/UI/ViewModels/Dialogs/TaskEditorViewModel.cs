using System;
using System.Collections.Generic;
using System.Linq;
using TaskManagementWinUI.DTOs;

namespace TaskManagementWinUI.UI.ViewModels.Dialogs
{
    // A wrapper class for TaskDto that implements INotifyPropertyChanged to allow UI updates.
    public partial class TaskEditorViewModel(TaskDto taskDto) : ViewModelBase
    {
        private readonly TaskDto _taskDto = taskDto;

        // Returns the underlying TaskDto object.
        public TaskDto GetDto() => _taskDto;

        // Gets or sets the task ID and notifies the UI of changes.
        public int Id
        {
            get => _taskDto.Id;
            set
            {
                if (_taskDto.Id == value) return;
                _taskDto.Id = value;
                OnPropertyChanged();
            }
        }

        // Gets or sets the task title and notifies the UI of changes.
        public string? Title
        {
            get => _taskDto.Title;
            set
            {
                if (_taskDto.Title == value) return;
                _taskDto.Title = value;
                OnPropertyChanged();
            }
        }

        // Gets or sets the task description and notifies the UI of changes.
        public string? Description
        {
            get => _taskDto.Description;
            set
            {
                if (_taskDto.Description == value) return;
                _taskDto.Description = value;
                OnPropertyChanged();
            }
        }

        // Gets or sets the task due date and notifies the UI of changes.
        public DateTime DueDate
        {
            get => _taskDto.DueDate;
            set
            {
                if (_taskDto.DueDate == value) return;
                _taskDto.DueDate = value;
                OnPropertyChanged();
            }
        }

        // Gets or sets the task status and notifies the UI of changes.
        public TaskStatus Status
        {
            get => _taskDto.Status;
            set
            {
                if (_taskDto.Status == value) return;
                _taskDto.Status = value;
                OnPropertyChanged();
            }
        }

        // Gets or sets the assigned user's ID and notifies the UI of changes.
        public int? AssignedToUserId
        {
            get => _taskDto.AssignedToUserId;
            set
            {
                if (_taskDto.AssignedToUserId == value) return;
                _taskDto.AssignedToUserId = value;
                OnPropertyChanged();
            }
        }

        // Gets or sets the project ID.
        public int ProjectId
        {
            get => _taskDto.ProjectId;
            set => _taskDto.ProjectId = value;
        }

        // Gets or sets the list of tags.
        public List<string> Tags
        {
            get => _taskDto.Tags;
            set => _taskDto.Tags = value;
        }

        // Gets or sets a comma-separated string of tags for easy UI binding.
        public string TagsAsText
        {
            get => string.Join(", ", Tags);
            set
            {
                Tags = [.. value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
                OnPropertyChanged();
            }
        }
    }
}