using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;
using TaskManagementWinUI.Infrastructure;
using TaskManagementWinUI.Infrastructure.Localization;
using TaskManagementWinUI.Services.Interfaces;

namespace TaskManagementWinUI.UI.ViewModels.Dialogs
{
    public partial class TaskDetailsViewModel : ViewModelBase
    {
        private readonly ITaskService _taskService;
        private readonly IUserService _userService;
        private readonly IDialogService _dialogService;
        private TaskEditorViewModel? _selectedTask;
        private string _newCommentText = string.Empty;
        public bool IsDataChanged { get; private set; }

        public DateTimeOffset Date { get; }
        public ObservableCollection<TaskEditorViewModel> Tasks { get; } = [];
        public ObservableCollection<CommentDto> Comments { get; } = [];
        public ObservableCollection<UserDto> AssignableUsers { get; } = [];

        public TaskEditorViewModel? SelectedTask
        {
            get => _selectedTask;
            set
            {
                if (SetProperty(ref _selectedTask, value))
                {
                    OnTaskSelected();
                    OnPropertyChanged(nameof(SelectedTaskDate));
                    OnPropertyChanged(nameof(SelectedTaskTime));
                }
            }
        }

        public string NewCommentText
        {
            get => _newCommentText;
            set
            {
                if (SetProperty(ref _newCommentText, value))
                    AddCommentCommand.RaiseCanExecuteChanged();
            }
        }

        public static Array TaskStatusValues => Enum.GetValues(typeof(DTOs.TaskStatus));

        public DateTimeOffset SelectedTaskDate
        {
            get => SelectedTask != null ? new DateTimeOffset(SelectedTask.DueDate) : DateTimeOffset.MinValue;
            set
            {
                if (SelectedTask == null || SelectedTask.DueDate.Date == value.Date) return;
                SelectedTask.DueDate = value.Date + SelectedTask.DueDate.TimeOfDay;
                OnPropertyChanged();
            }
        }

        public TimeSpan SelectedTaskTime
        {
            get => SelectedTask?.DueDate.TimeOfDay ?? TimeSpan.Zero;
            set
            {
                if (SelectedTask == null || SelectedTask.DueDate.TimeOfDay == value) return;
                SelectedTask.DueDate = SelectedTask.DueDate.Date + value;
                OnPropertyChanged();
            }
        }

        public RelayCommand SaveTaskCommand { get; }
        public RelayCommand AddNewTaskCommand { get; }
        public RelayCommand AddCommentCommand { get; }

        // Initializes the ViewModel, injects services, and sets up commands.
        public TaskDetailsViewModel(DateTime date, IEnumerable<TaskDto> tasks, ITaskService taskService, IUserService userService)
        {
            _taskService = taskService;
            _userService = userService;
            _dialogService = App.ServiceProvider!.GetRequiredService<IDialogService>();
            Date = new DateTimeOffset(date);

            foreach (var task in tasks)
            {
                Tasks.Add(new TaskEditorViewModel(task));
            }

            SaveTaskCommand = new RelayCommand(async _ => await SaveTaskAsync(), _ => SelectedTask != null);
            AddNewTaskCommand = new RelayCommand(_ => AddNewTask());
            AddCommentCommand = new RelayCommand(async _ => await AddCommentAsync(), _ => SelectedTask != null && !string.IsNullOrWhiteSpace(NewCommentText) && SelectedTask.Id != 0);

            _ = LoadUsersAsync();

            if (!Tasks.Any())
            {
                AddNewTask();
            }
            else
            {
                SelectedTask = Tasks.FirstOrDefault();
            }
        }

        // Asynchronously loads the list of assignable users from the service.
        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                AssignableUsers.Clear();
                AssignableUsers.Add(new UserDto { Id = 0, FullName = "[Unassigned]" });
                foreach (var user in users.Where(u => u.Role == "User"))
                {
                    AssignableUsers.Add(user);
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowMessageDialogAsync("User Load Error", $"Could not load users: {ex.Message}");
            }
        }

        // Handles logic when a different task is selected from the list.
        private void OnTaskSelected()
        {
            NewCommentText = string.Empty;
            _ = LoadCommentsForSelectedTaskAsync();
            RaiseAllCommandsCanExecuteChanged();
            OnPropertyChanged(nameof(SelectedTaskDate));
            OnPropertyChanged(nameof(SelectedTaskTime));
        }

        // Creates a new, unsaved task and sets it as the selected one.
        private void AddNewTask()
        {
            var newTaskDto = new TaskDto
            {
                Title = TranslationSource.Instance["NewTaskTitle"],
                DueDate = Date.DateTime,
                ProjectId = 1,
                Status = DTOs.TaskStatus.InProgress,
                Tags = []
            };
            var newTaskVM = new TaskEditorViewModel(newTaskDto);
            Tasks.Add(newTaskVM);
            SelectedTask = newTaskVM;
        }

        // Saves the currently selected task, handling both creation and updates.
        public async Task SaveTaskAsync()
        {
            if (SelectedTask == null || string.IsNullOrWhiteSpace(SelectedTask.Title)) return;

            int? assignedUserId = SelectedTask.AssignedToUserId == 0 ? null : SelectedTask.AssignedToUserId;

            try
            {
                if (SelectedTask.Id == 0)
                {
                    var request = new CreateTaskRequest
                    {
                        Title = SelectedTask.Title,
                        Description = SelectedTask.Description,
                        DueDate = SelectedTask.DueDate,
                        Status = SelectedTask.Status,
                        AssignedToUserId = assignedUserId,
                        ProjectId = SelectedTask.ProjectId,
                        Tags = SelectedTask.Tags
                    };
                    var newId = await _taskService.AddTaskAsync(request);
                    SelectedTask.Id = newId;
                    RaiseAllCommandsCanExecuteChanged();
                    await AppMessenger.NotifyTaskDataChanged();
                }
                else
                {
                    var request = new UpdateTaskRequest
                    {
                        Id = SelectedTask.Id,
                        Title = SelectedTask.Title,
                        Description = SelectedTask.Description,
                        DueDate = SelectedTask.DueDate,
                        Status = SelectedTask.Status,
                        AssignedToUserId = assignedUserId,
                        ProjectId = SelectedTask.ProjectId,
                        Tags = SelectedTask.Tags
                    };
                    await _taskService.UpdateTaskAsync(request);
                }
                IsDataChanged = true;
                await AppMessenger.NotifyTaskDataChanged();
            }
            catch (Exception ex)
            {
                await _dialogService.ShowMessageDialogAsync("Save Error", $"Failed to save task: {ex.Message}");
            }
        }

        // Deletes the specified task (or selected if none specified) after user confirmation.
        public async Task<bool> DeleteTaskAsync()
        {
            if (SelectedTask == null) return false;

            try
            {
                bool success = true;
                if (SelectedTask.Id != 0)
                {
                    success = await _taskService.DeleteTaskAsync(SelectedTask.Id);
                }

                if (success)
                {
                    Tasks.Remove(SelectedTask);
                    SelectedTask = Tasks.FirstOrDefault();
                    if (!Tasks.Any())
                    {
                        AddNewTask();
                    }
                    OnPropertyChanged(nameof(Tasks));
                    IsDataChanged = true;
                    await AppMessenger.NotifyTaskDataChanged();
                    return true;
                }
                else
                {
                    await _dialogService.ShowMessageDialogAsync("Error", "Failed to delete task from server.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowMessageDialogAsync("Error", $"Failed to delete task: {ex.Message}");
                return false;
            }
        }

        // Asynchronously loads comments for the currently selected task.
        private async Task LoadCommentsForSelectedTaskAsync()
        {
            Comments.Clear();
            if (SelectedTask == null || SelectedTask.Id == 0) return;
            var comments = await _taskService.GetCommentsForTaskAsync(SelectedTask.Id);
            foreach (var comment in comments) Comments.Add(comment);
        }

        // Creates and saves a new comment for the selected task.
        private async Task AddCommentAsync()
        {
            if (SelectedTask == null || SelectedTask.Id == 0 || string.IsNullOrWhiteSpace(NewCommentText)) return;

            try
            {
                await _taskService.AddCommentAsync(new CreateCommentRequest { Text = NewCommentText, TaskId = SelectedTask.Id });
                await LoadCommentsForSelectedTaskAsync();
                NewCommentText = string.Empty;
            }
            catch (Exception ex)
            {
                await _dialogService.ShowMessageDialogAsync("Comment Error", $"Failed to add comment: {ex.Message}");
            }
        }

        // Refreshes the CanExecute status of all commands.
        private void RaiseAllCommandsCanExecuteChanged()
        {
            SaveTaskCommand?.RaiseCanExecuteChanged();
            AddCommentCommand?.RaiseCanExecuteChanged();
        }
    }
}