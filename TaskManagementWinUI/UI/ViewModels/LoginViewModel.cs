using System;
using System.Linq;
using System.Threading.Tasks;
using TaskManagementWinUI.Infrastructure;
using TaskManagementWinUI.Infrastructure.Localization;
using TaskManagementWinUI.Services;
using TaskManagementWinUI.Services.Interfaces;
using TaskManagementWinUI.UI.Views.Pages;

namespace TaskManagementWinUI.UI.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly INavigationService _navigationService;
        private readonly ITaskService _taskService;
        private readonly NotificationService _notificationService;
        private readonly ISettingsService _settingsService;
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;

        // Gets or sets the username and updates the command's state.
        public string Username
        {
            get => _username;
            set
            {
                if (SetProperty(ref _username, value))
                    LoginCommand.RaiseCanExecuteChanged();
            }
        }

        // Gets or sets the password and updates the command's state.
        public string Password
        {
            get => _password;
            set
            {
                if (SetProperty(ref _password, value))
                    LoginCommand.RaiseCanExecuteChanged();
            }
        }

        public string ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }
        public RelayCommand LoginCommand { get; }

        // Initializes a new instance of the LoginViewModel.
        public LoginViewModel(IAuthService authService, INavigationService navigationService, NotificationService notificationService, 
                              ITaskService taskService, ISettingsService settingsService)
        {
            _authService = authService;
            _navigationService = navigationService;
            _notificationService = notificationService;
            _taskService = taskService;
            _settingsService = settingsService;
            LoginCommand = new RelayCommand(async _ => await LoginAsync(), _ => CanLogin());
        }

        // Checks if the login command can be executed.
        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);
        }

        // Performs the asynchronous login operation.
        private async Task LoginAsync()
        {
            try
            {
                ErrorMessage = string.Empty;
                var success = await _authService.LoginAsync(Username, Password);
                if (success)
                {
                    await _notificationService.ConnectAsync();
                    var userId = _authService.CurrentUserId;
                    if (userId.HasValue)
                    {
                        var lastCheck = _settingsService.LastCheckedNotifications ?? DateTime.MinValue;
                        var tasks = await _taskService.GetUpdatedTasksForUserAsync(userId.Value.ToString(), lastCheck);

                        if (tasks.Count != 0)
                        {
                            NotificationService.ShowStartupTaskNotifications(tasks);
                        }
                        _settingsService.LastCheckedNotifications = DateTime.UtcNow;
                    }
                    _navigationService.NavigateTo(typeof(MainPage));
                }
                else
                {
                    ErrorMessage = TranslationSource.Instance["InvalidCredentialsError"];
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"{TranslationSource.Instance["LoginException"]}: {ex.Message}";
            }
        }
    }
}