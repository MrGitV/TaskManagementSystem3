using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;
using TaskManagementWinUI.Infrastructure;
using TaskManagementWinUI.Infrastructure.Localization;
using TaskManagementWinUI.Services.Interfaces;
using TaskManagementWinUI.UI.Views.Pages;

namespace TaskManagementWinUI.UI.ViewModels
{
    // ViewModel for the calendar view.
    public partial class CalendarViewModel : ViewModelBase, IDisposable
    {
        private readonly IAuthService _authService;
        private readonly ITaskService _taskService;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;
        private DateTime _currentDate;
        private ObservableCollection<DayCellViewModel> _days = [];
        private string? _monthYearHeader;
        private List<TaskDto> _allTasksForMonth = [];

        public DateTime CurrentDate { get => _currentDate; set { if (SetProperty(ref _currentDate, value)) OnCurrentDateChanged(); } }
        public ObservableCollection<DayCellViewModel> Days { get => _days; set => SetProperty(ref _days, value); }
        public string? MonthYearHeader { get => _monthYearHeader; set => SetProperty(ref _monthYearHeader, value); }
        public bool IsAdmin => _authService.CurrentRole == "Admin";
        public RelayCommand PreviousMonthCommand { get; }
        public RelayCommand NextMonthCommand { get; }
        public RelayCommand<DayCellViewModel> DaySelectedCommand { get; }
        public RelayCommand LogoutCommand { get; }

        // Initializes the calendar ViewModel.
        public CalendarViewModel(IAuthService authService, ITaskService taskService, IDialogService dialogService, INavigationService navigationService)
        {
            _authService = authService;
            _taskService = taskService;
            _dialogService = dialogService;
            _navigationService = navigationService;
            _currentDate = DateTime.Today;

            AppMessenger.TaskDataChanged += OnTaskDataChanged;
            TranslationSource.Instance.PropertyChanged += OnLanguageChanged;
            PreviousMonthCommand = new RelayCommand(_ => CurrentDate = CurrentDate.AddMonths(-1));
            NextMonthCommand = new RelayCommand(_ => CurrentDate = CurrentDate.AddMonths(1));
            DaySelectedCommand = new RelayCommand<DayCellViewModel>(async day => await OnDaySelected(day), day => day != null && !day.IsEmpty);
            LogoutCommand = new RelayCommand(_ => Logout());
            OnCurrentDateChanged();
        }

        // Logs the user out and navigates to the login page.
        private void Logout()
        {
            _authService.Logout();
            _navigationService.NavigateTo(typeof(LoginPage));
        }

        // Handles the selection of a day in the calendar, opening a details dialog.
        private async Task OnDaySelected(DayCellViewModel? dayCell)
        {
            if (dayCell == null || dayCell.IsEmpty) return;

            bool dataHasChanged = false;

            try
            {
                if (IsAdmin)
                {
                    dataHasChanged = await _dialogService.ShowTaskDetailsDialogAsync(dayCell.Date, dayCell.Tasks.Select(t => t.TaskData));
                }
                else
                {
                    var tasksOnDate = _allTasksForMonth.Where(t => t.DueDate.Date == dayCell.Date.Date).ToList();
                    dataHasChanged = await _dialogService.ShowUserTaskViewDialogAsync(tasksOnDate);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error showing dialog: {ex.Message}");
            }

            if (dataHasChanged)
            {
                await LoadCalendarAsync();
            }
        }

        // Asynchronously loads all task data for the currently viewed month.
        public async Task LoadCalendarAsync()
        {
            if (_authService.CurrentUserId == null) return;

            try
            {
                var firstDayOfMonth = new DateTime(CurrentDate.Year, CurrentDate.Month, 1);
                var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

                _allTasksForMonth = [];
                _allTasksForMonth = IsAdmin
                    ? await _taskService.GetAllTasksForDateRangeAsync(firstDayOfMonth, lastDayOfMonth)
                    : await _taskService.GetTasksForUserAsync(_authService.CurrentUserId.Value.ToString(), firstDayOfMonth, lastDayOfMonth);

                var newDays = new ObservableCollection<DayCellViewModel>();
                int offset = ((int)firstDayOfMonth.DayOfWeek - (int)CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek + 7) % 7;

                for (int i = 0; i < offset; i++)
                    newDays.Add(new DayCellViewModel());

                for (int day = 1; day <= lastDayOfMonth.Day; day++)
                {
                    var date = new DateTime(CurrentDate.Year, CurrentDate.Month, day);
                    var tasksForDay = _allTasksForMonth.Where(t => t.DueDate.Date == date.Date).ToList();
                    newDays.Add(new DayCellViewModel(date, tasksForDay));
                }

                Days = newDays;
            }
            catch (Exception ex)
            {
                await _dialogService.ShowMessageDialogAsync("Error loading calendar", $"Could not load tasks: {ex.Message}");
                Days.Clear();
            }
        }

        // Updates the UI when the current date (month/year) changes.
        private void OnCurrentDateChanged()
        {
            UpdateMonthYearHeader();
            _ = LoadCalendarAsync();
        }

        // Reload data
        private async Task OnTaskDataChanged()
        {
            await LoadCalendarAsync();
        }

        // Updates the month and year header text based on the current culture.
        private void UpdateMonthYearHeader() => MonthYearHeader = $"{TranslationSource.Instance[$"Month{CurrentDate.Month}"]} {CurrentDate.Year}";

        // Handles language change to update the header.
        private void OnLanguageChanged(object? _, PropertyChangedEventArgs __) => UpdateMonthYearHeader();

        // Disposes resources and unsubscribes from events to prevent memory leaks.
        public void Dispose()
        {
            TranslationSource.Instance.PropertyChanged -= OnLanguageChanged;
            AppMessenger.TaskDataChanged -= OnTaskDataChanged;
            GC.SuppressFinalize(this);
        }
    }
}