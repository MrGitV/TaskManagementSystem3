using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;
using TaskManagementWinUI.Infrastructure;
using TaskManagementWinUI.Services.Interfaces;

namespace TaskManagementWinUI.UI.ViewModels.Dialogs
{
    // ViewModel for assigning tasks to a specific user.
    public partial class TaskAssignmentViewModel : ViewModelBase
    {
        private readonly ITaskService _taskService;
        public UserDto User { get; }
        public ObservableCollection<TaskAssignmentItem> Tasks { get; } = [];
        public RelayCommand SaveCommand { get; }

        // Initializes the ViewModel.
        public TaskAssignmentViewModel(UserDto user, ITaskService taskService)
        {
            User = user;
            _taskService = taskService;
            SaveCommand = new RelayCommand(async _ => await SaveAssignments(), _ => Tasks.Any(t => t.IsDirty));
        }

        // Loads all available tasks and marks their assignment status for the current user.
        public async Task LoadTasksAsync()
        {
            var allTasks = await _taskService.GetAllTasksAsync();
            Tasks.Clear();

            foreach (var task in allTasks.Where(t => t.Status != DTOs.TaskStatus.Completed || t.AssignedToUserId == User.Id))
            {
                bool isCurrentlyAssigned = task.AssignedToUserId == User.Id;
                Tasks.Add(new TaskAssignmentItem(task, isCurrentlyAssigned));
            }
        }

        // Saves any changes made to task assignments.
        public async Task SaveAssignments()
        {
            var tasksToUpdate = Tasks.Where(t => t.IsDirty).ToList();
            foreach (var item in tasksToUpdate)
            {
                var updateRequest = new UpdateTaskRequest
                {
                    Id = item.Task.Id,
                    Title = item.Task.Title,
                    Description = item.Task.Description,
                    DueDate = item.Task.DueDate,
                    Status = item.Task.Status,
                    AssignedToUserId = item.IsAssigned ? User.Id : null,
                    ProjectId = item.Task.ProjectId,
                    Tags = item.Task.Tags
                };

                await _taskService.UpdateTaskAsync(updateRequest);

                item.Task.AssignedToUserId = updateRequest.AssignedToUserId;
                item.ResetDirtyFlag();
            }
        }
    }

    // Represents a task item in the assignment list.
    public partial class TaskAssignmentItem(TaskDto task, bool isAssigned) : ViewModelBase
    {
        private readonly TaskDto _task = task;
        private bool _isAssigned = isAssigned;
        private bool _originalIsAssigned = isAssigned;

        public TaskDto Task => _task;

        public bool IsAssigned
        {
            get => _isAssigned;
            set
            {
                if (SetProperty(ref _isAssigned, value))
                {
                    OnPropertyChanged(nameof(IsDirty));
                }
            }
        }

        public bool IsDirty => _isAssigned != _originalIsAssigned;

        public void ResetDirtyFlag()
        {
            _originalIsAssigned = _isAssigned;
            OnPropertyChanged(nameof(IsDirty));
        }
    }
}