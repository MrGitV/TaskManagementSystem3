using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;
using TaskManagementWinUI.Infrastructure;
using TaskManagementWinUI.Services.Interfaces;

namespace TaskManagementWinUI.UI.ViewModels.Dialogs
{
    // ViewModel for viewing tasks assigned to a non-admin user.
    public partial class UserTaskViewViewModel : ViewModelBase
    {
        private readonly ITaskService _taskService;
        private TaskDto? _selectedTask;
        private string _newCommentText = string.Empty;

        public ObservableCollection<TaskDto> Tasks { get; }
        public ObservableCollection<CommentDto> Comments { get; } = [];
        public TaskDto? SelectedTask { get => _selectedTask; set { if (SetProperty(ref _selectedTask, value)) OnTaskSelected(); } }
        public string NewCommentText { get => _newCommentText; set { if (SetProperty(ref _newCommentText, value)) AddCommentCommand.RaiseCanExecuteChanged(); } }
        public RelayCommand AddCommentCommand { get; }

        // Initializes the ViewModel.
        public UserTaskViewViewModel(IEnumerable<TaskDto> tasks, ITaskService taskService)
        {
            _taskService = taskService;
            Tasks = new ObservableCollection<TaskDto>(tasks);
            SelectedTask = Tasks.FirstOrDefault();
            AddCommentCommand = new RelayCommand(async _ => await AddCommentAsync(), _ => SelectedTask != null && !string.IsNullOrWhiteSpace(NewCommentText));
        }

        // Handles logic when a new task is selected.
        private void OnTaskSelected() => _ = LoadCommentsForSelectedTaskAsync();

        // Loads comments for the currently selected task.
        private async Task LoadCommentsForSelectedTaskAsync()
        {
            if (SelectedTask == null || SelectedTask.Id == 0)
            {
                Comments.Clear();
                return;
            }
            var comments = await _taskService.GetCommentsForTaskAsync(SelectedTask.Id);
            Comments.Clear();
            foreach (var comment in comments) Comments.Add(comment);
        }

        // Adds a new comment to the selected task.
        private async Task AddCommentAsync()
        {
            if (SelectedTask == null) return;
            await _taskService.AddCommentAsync(new CreateCommentRequest { Text = NewCommentText, TaskId = SelectedTask.Id });
            await LoadCommentsForSelectedTaskAsync();
            NewCommentText = string.Empty;
        }
    }
}