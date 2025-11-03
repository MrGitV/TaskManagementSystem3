using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;
using TaskManagementWinUI.Infrastructure;
using TaskManagementWinUI.Infrastructure.Localization;
using TaskManagementWinUI.Services.Interfaces;

namespace TaskManagementWinUI.UI.ViewModels
{
    // A small helper class to manage sort options with localization.
    public class SortOptionViewModel
    {
        public required string DisplayName { get; set; }
        public required string InternalName { get; set; }
    }

    // ViewModel for the task list page, handling sorting, filtering, and display.
    public partial class TaskListViewModel : ViewModelBase, IDisposable
    {
        private readonly ITaskService _taskService;
        private readonly IAuthService _authService;
        private readonly IDialogService _dialogService;
        private List<TaskViewModel> _allTasks = [];
        private ObservableCollection<TaskViewModel> _filteredTasks = [];
        private string _searchText = string.Empty;
        private string _selectedSort = "DueDate";

        public ObservableCollection<TaskViewModel> FilteredTasks { get => _filteredTasks; set => SetProperty(ref _filteredTasks, value); }
        public List<TaskViewModel> AllTasks { get; private set; } = [];
        public string SearchText { get => _searchText; set { if (SetProperty(ref _searchText, value)) { FilterAndSortTasks(); } } }
        public string SelectedSort { get => _selectedSort; set { if (SetProperty(ref _selectedSort, value)) { FilterAndSortTasks(); } } }
        public ObservableCollection<SortOptionViewModel> SortOptions { get; }
        public bool IsAdmin => _authService.CurrentRole == "Admin";
        public RelayCommand AddNewTaskCommand { get; }
        public RelayCommand<TaskViewModel> DeleteTaskCommand { get; }

        // Initializes the ViewModel and injects required services.
        public TaskListViewModel(ITaskService taskService, IAuthService authService, IDialogService dialogService)
        {
            _taskService = taskService;
            _authService = authService;
            _dialogService = dialogService;

            SortOptions = [];
            UpdateSortOptions();

            AddNewTaskCommand = new RelayCommand(async _ => await AddNewTask(), _ => IsAdmin);
            DeleteTaskCommand = new RelayCommand<TaskViewModel>(async vm => await DeleteTaskAsync(vm), vm => IsAdmin && vm != null);
            TranslationSource.Instance.PropertyChanged += OnLanguageChanged;
            AppMessenger.TaskDataChanged += OnTaskDataChanged;
        }

        // Reload data
        private async Task OnTaskDataChanged()
        {
            await LoadTasks();
        }

        private void OnLanguageChanged(object? sender, PropertyChangedEventArgs e)
        {
            UpdateSortOptions();
        }

        private void UpdateSortOptions()
        {
            SortOptions.Clear();
            SortOptions.Add(new SortOptionViewModel { InternalName = "DueDate", DisplayName = TranslationSource.Instance["SortBy_DueDate"] });
            SortOptions.Add(new SortOptionViewModel { InternalName = "Title", DisplayName = TranslationSource.Instance["SortBy_Title"] });
            SortOptions.Add(new SortOptionViewModel { InternalName = "Tags", DisplayName = TranslationSource.Instance["SortBy_Tags"] });
        }

        // Asynchronously loads tasks from the service based on user role.
        public async Task LoadTasks()
        {
            try
            {
                List<TaskDto> taskDtos;
                if (IsAdmin)
                {
                    taskDtos = await _taskService.GetAllTasksAsync(1, 1000);
                }
                else
                {
                    var userId = _authService.CurrentUserId;
                    if (userId.HasValue)
                    {
                        taskDtos = await _taskService.GetTasksForUserAsync(userId.Value.ToString(), DateTime.MinValue, DateTime.MaxValue);
                    }
                    else
                    {
                        taskDtos = [];
                    }
                }

                _allTasks = [.. taskDtos.Select(dto => new TaskViewModel(dto))];
                AllTasks = _allTasks;
                FilterAndSortTasks();
                OnPropertyChanged(nameof(IsAdmin));
            }
            catch (Exception ex)
            {
                await _dialogService.ShowMessageDialogAsync("Error Loading Tasks", ex.Message);
                _allTasks.Clear();
                FilteredTasks.Clear();
            }
        }

        // Opens a dialog for creating a new task with the current date
        private async Task AddNewTask()
        {
            var result = await _dialogService.ShowTaskDetailsDialogAsync(DateTime.Now, []);
            if (result)
            {
                await LoadTasks();
            }
        }

        // Deletes the specified task after confirmation.
        private async Task DeleteTaskAsync(TaskViewModel? taskVM)
        {
            if (taskVM == null) return;

            var message = string.Format(TranslationSource.Instance["ConfirmDeleteTaskMessage"], taskVM.Title);
            var title = TranslationSource.Instance["ConfirmDeletionCaption"];

            if (await _dialogService.ShowConfirmationDialogAsync(title, message))
            {
                try
                {
                    var success = await _taskService.DeleteTaskAsync(taskVM.Id);
                    if (success)
                    {
                        var taskToRemove = _allTasks.FirstOrDefault(t => t.Id == taskVM.Id);
                        if (taskToRemove != null)
                        {
                            _allTasks.Remove(taskToRemove);
                            FilterAndSortTasks();
                        }

                        await _dialogService.ShowMessageDialogAsync("Success", "Task deleted successfully.");
                        await AppMessenger.NotifyTaskDataChanged();
                    }
                    else
                    {
                        await _dialogService.ShowMessageDialogAsync("Error", "Failed to delete task.");
                    }
                }
                catch (Exception ex)
                {
                    await _dialogService.ShowMessageDialogAsync("Error", $"An exception occurred: {ex.Message}");
                }
            }
        }

        // Filters and sorts the tasks based on current search and sort criteria.
        private void FilterAndSortTasks()
        {
            IEnumerable<TaskViewModel> tasks = _allTasks;

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                if (SearchText.StartsWith('#'))
                {
                    var tag = SearchText[1..];
                    if (!string.IsNullOrEmpty(tag))
                    {
                        tasks = tasks.Where(t => t.Tags.Any(tt => tt.Contains(tag, StringComparison.OrdinalIgnoreCase)));
                    }
                }
                else
                {
                    tasks = tasks.Where(t => t.Title != null && t.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
                }
            }

            tasks = SelectedSort switch
            {
                "Title" => tasks.OrderBy(t => t.Title),
                "Tags" => tasks.OrderBy(t => t.Tags.FirstOrDefault()),
                _ => tasks.OrderBy(t => t.DueDate),
            };
            FilteredTasks = new ObservableCollection<TaskViewModel>(tasks);
        }

        public void Dispose()
        {
            TranslationSource.Instance.PropertyChanged -= OnLanguageChanged;
            AppMessenger.TaskDataChanged -= OnTaskDataChanged;
            GC.SuppressFinalize(this);
        }
    }
}