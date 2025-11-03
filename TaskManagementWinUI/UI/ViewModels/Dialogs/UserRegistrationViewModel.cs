using Microsoft.UI.Xaml.Media;
using System;
using System.Net;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;
using TaskManagementWinUI.Infrastructure;
using TaskManagementWinUI.Infrastructure.Localization;
using TaskManagementWinUI.Services.Interfaces;
using static Microsoft.UI.Colors;

namespace TaskManagementWinUI.UI.ViewModels.Dialogs
{
    // ViewModel for the user registration dialog.
    public partial class UserRegistrationViewModel : ViewModelBase
    {
        private readonly IUserService _userService;
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _fullName = string.Empty;
        private string _statusMessage = string.Empty;
        private Brush _statusMessageColor = new SolidColorBrush(Transparent);

        public string Username { get => _username; set { if (SetProperty(ref _username, value)) RegisterCommand.RaiseCanExecuteChanged(); } }
        public string Password { get => _password; set { if (SetProperty(ref _password, value)) RegisterCommand.RaiseCanExecuteChanged(); } }
        public string FullName { get => _fullName; set { if (SetProperty(ref _fullName, value)) RegisterCommand.RaiseCanExecuteChanged(); } }
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
        public Brush StatusMessageColor { get => _statusMessageColor; set => SetProperty(ref _statusMessageColor, value); }

        public RelayCommand RegisterCommand { get; }

        // Initializes the ViewModel.
        public UserRegistrationViewModel(IUserService userService)
        {
            _userService = userService;
            RegisterCommand = new RelayCommand(async _ => await RegisterUserAsync(), CanRegister);
        }

        // Checks if the registration form is valid for execution.
        private bool CanRegister(object? _) => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password) && !string.IsNullOrWhiteSpace(FullName);

        // Handles the user registration logic.
        public async Task<bool> RegisterUserAsync()
        {
            try
            {
                var response = await _userService.CreateUserAsync(new CreateUserRequest { Username = Username, Password = Password, FullName = FullName });
                if (response.IsSuccessStatusCode)
                {
                    StatusMessage = TranslationSource.Instance["RegistrationSuccess"];
                    StatusMessageColor = new SolidColorBrush(Green);
                    return true;
                }
                StatusMessage = response.StatusCode == HttpStatusCode.Conflict ? TranslationSource.Instance["UsernameExistsError"] : TranslationSource.Instance["RegistrationError"];
                StatusMessageColor = new SolidColorBrush(Red);
                return false;
            }
            catch (Exception ex)
            {
                StatusMessage = $"{TranslationSource.Instance["RegistrationError"]}: {ex.Message}";
                StatusMessageColor = new SolidColorBrush(Red);
                return false;
            }
        }
    }
}