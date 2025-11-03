using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System.Linq;
using TaskManagementWinUI.Services.Interfaces;
using TaskManagementWinUI.UI.ViewModels;

namespace TaskManagementWinUI.UI.Views.Pages
{
    // A page that displays a filterable and sortable list of tasks.
    public sealed partial class TaskListPage : Page
    {
        public TaskListViewModel ViewModel { get; }
        private readonly IDialogService _dialogService;
        private readonly IAuthService _authService;

        // Initializes the page and its ViewModel.
        public TaskListPage()
        {
            InitializeComponent();
            ViewModel = App.ServiceProvider!.GetRequiredService<TaskListViewModel>();
            _dialogService = App.ServiceProvider!.GetRequiredService<IDialogService>();
            _authService = App.ServiceProvider!.GetRequiredService<IAuthService>();
            DataContext = ViewModel;
        }

        // Refreshes the task list when the user navigates to this page.
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await ViewModel.LoadTasks();
        }

        // Handles item click events on the task list view.
        private async void TaskListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            System.ArgumentNullException.ThrowIfNull(sender);
            if (e.ClickedItem is not TaskViewModel clickedTaskVM) return;

            bool result;
            var clickedTaskDto = clickedTaskVM.TaskData;

            if (_authService.CurrentRole == "Admin")
            {
                var allTasksOnDate = ViewModel.AllTasks
                    .Where(t => t.DueDate.Date == clickedTaskDto.DueDate.Date)
                    .Select(vm => vm.TaskData)
                    .ToList();
                result = await _dialogService.ShowTaskDetailsDialogAsync(clickedTaskDto.DueDate, allTasksOnDate);
            }
            else
            {
                var tasksForUserOnDate = ViewModel.AllTasks
                    .Where(t => t.DueDate.Date == clickedTaskDto.DueDate.Date)
                    .Select(vm => vm.TaskData)
                    .ToList();
                result = await _dialogService.ShowUserTaskViewDialogAsync(tasksForUserOnDate);
            }

            if (result)
            {
                await ViewModel.LoadTasks();
            }
        }
    }
}