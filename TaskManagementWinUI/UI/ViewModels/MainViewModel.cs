using Microsoft.UI.Xaml;
using TaskManagementWinUI.Infrastructure;
using TaskManagementWinUI.Services.Interfaces;
using TaskManagementWinUI.UI.Views.Pages;

namespace TaskManagementWinUI.UI.ViewModels
{
    // ViewModel for the main page, acting as a container for other view models.
    public partial class MainViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;
        private readonly INavigationService _navigationService;

        public CalendarViewModel CalendarViewModel { get; }
        public AdminViewModel AdminViewModel { get; }

        public bool IsAdmin => _authService.CurrentRole == "Admin";
        public Visibility AdminPanelVisibility => IsAdmin ? Visibility.Visible : Visibility.Collapsed;

        public RelayCommand LogoutCommand { get; }

        // Initializes the main ViewModel.
        public MainViewModel(IAuthService authService, INavigationService navigationService, CalendarViewModel calendarVM, AdminViewModel adminVM)
        {
            _authService = authService;
            _navigationService = navigationService;
            CalendarViewModel = calendarVM;
            AdminViewModel = adminVM;
            LogoutCommand = new RelayCommand(_ => Logout());
        }

        // Call this method after login to update UI properties
        public void UpdateUserRoleDependentProperties()
        {
            OnPropertyChanged(nameof(IsAdmin));
            OnPropertyChanged(nameof(AdminPanelVisibility));
        }

        // Logs the user out and navigates to the login page.
        private void Logout()
        {
            _authService.Logout();
            _navigationService.NavigateTo(typeof(LoginPage));
        }
    }
}