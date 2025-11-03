using System;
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
    // ViewModel for admin panel functionality.
    public partial class AdminViewModel : ViewModelBase, IDisposable
    {
        private readonly IUserService _userService;
        private readonly IAuthService _authService;
        private readonly IDialogService _dialogService;
        private ObservableCollection<UserViewModel> _users = [];
        private string _usernameHeader = TranslationSource.Instance["UsernameField"];
        private string _fullNameHeader = TranslationSource.Instance["FullNameField"];
        private string _taskCountHeader = TranslationSource.Instance["TaskCount"];
        private string _actionsHeader = TranslationSource.Instance["ActionsHeader"];

        public string UsernameHeader { get => _usernameHeader; private set => SetProperty(ref _usernameHeader, value); }
        public string FullNameHeader { get => _fullNameHeader; private set => SetProperty(ref _fullNameHeader, value); }
        public string TaskCountHeader { get => _taskCountHeader; private set => SetProperty(ref _taskCountHeader, value); }
        public string ActionsHeader { get => _actionsHeader; private set => SetProperty(ref _actionsHeader, value); }
        public ObservableCollection<UserViewModel> Users { get => _users; set => SetProperty(ref _users, value); }

        // Add these properties for the AdminPage code-behind
        public IUserService UserService => _userService;
        public RelayCommand<UserViewModel> DeleteUserCommand { get; }
        public RelayCommand<UserViewModel> OpenAssignmentCommand { get; }
        public RelayCommand RefreshCommand { get; }

        // Initializes the admin ViewModel with required services.
        public AdminViewModel(IUserService userService, IAuthService authService, IDialogService dialogService)
        {
            _userService = userService;
            _authService = authService;
            _dialogService = dialogService;

            DeleteUserCommand = new RelayCommand<UserViewModel>(async user => await DeleteUserAsync(user), user => user != null);
            OpenAssignmentCommand = new RelayCommand<UserViewModel>(async user => await OpenAssignmentDialogAsync(user), user => user != null);
            RefreshCommand = new RelayCommand(async _ => await RefreshUsersAsync());
            TranslationSource.Instance.PropertyChanged += OnLanguageChanged;
        }

        // Notify the UI that all header properties have changed.
        private void OnLanguageChanged(object? sender, PropertyChangedEventArgs e)
        {
            UsernameHeader = TranslationSource.Instance["UsernameField"];
            FullNameHeader = TranslationSource.Instance["FullNameField"];
            TaskCountHeader = TranslationSource.Instance["TaskCount"];
            ActionsHeader = TranslationSource.Instance["ActionsHeader"];
        }

        // Refreshes the list of users from the service.
        public async Task RefreshUsersAsync()
        {
            if (_authService.CurrentRole != "Admin") return;
            try
            {
                var userModels = await _userService.GetAllUsersAsync();
                Users.Clear();
                if (userModels != null)
                {
                    foreach (var user in userModels.Where(u => u.Role == UserRole.User.ToString()))
                    {
                        Users.Add(new UserViewModel(user));
                    }
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowMessageDialogAsync("Error", $"Failed to load users: {ex.Message}");
            }
        }

        // Opens the task assignment dialog for the selected user.
        private async Task OpenAssignmentDialogAsync(UserViewModel? userViewModel)
        {
            if (userViewModel == null) return;
            try
            {
                if (await _dialogService.ShowTaskAssignmentDialogAsync(userViewModel.UserData))
                {
                    await RefreshUsersAsync();
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowMessageDialogAsync("Operation Failed", $"Could not open task assignment window: {ex.Message}");
            }
        }

        // Deletes the specified user after confirmation.
        private async Task DeleteUserAsync(UserViewModel? userToDelete)
        {
            if (userToDelete == null) return;
            var message = string.Format(TranslationSource.Instance["ConfirmDeleteUserMessage"], userToDelete.Username);
            if (await _dialogService.ShowConfirmationDialogAsync(TranslationSource.Instance["ConfirmDeletionCaption"], message))
            {
                try
                {
                    if (await _userService.DeleteUserAsync(userToDelete.Id))
                    {
                        var userInCollection = Users.FirstOrDefault(u => u.Id == userToDelete.Id);
                        if (userInCollection != null)
                        {
                            Users.Remove(userInCollection);
                        }
                    }
                    else
                    {
                        await _dialogService.ShowMessageDialogAsync("Error", "Failed to delete user. The user might not exist anymore or there was a server error.");
                    }
                }
                catch (Exception ex)
                {
                    await _dialogService.ShowMessageDialogAsync("Error", $"An exception occurred while deleting user: {ex.Message}");
                }
            }
        }

        // Unsubscribe from event to prevent memory leaks.
        public void Dispose()
        {
            TranslationSource.Instance.PropertyChanged -= OnLanguageChanged;
            GC.SuppressFinalize(this);
        }
    }
}