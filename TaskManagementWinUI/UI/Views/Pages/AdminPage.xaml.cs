using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using TaskManagementWinUI.Services.Interfaces;
using TaskManagementWinUI.UI.ViewModels;

namespace TaskManagementWinUI.UI.Views.Pages
{
    // A page for administrator functions, such as user management.
    public sealed partial class AdminPage : Page
    {
        public AdminViewModel ViewModel { get; }
        private readonly IDialogService _dialogService;
        private bool _isDialogOpen;

        // Initializes the AdminPage.
        public AdminPage()
        {
            InitializeComponent();
            ViewModel = App.ServiceProvider!.GetRequiredService<AdminViewModel>();
            _dialogService = App.ServiceProvider!.GetRequiredService<IDialogService>();
            DataContext = ViewModel;
            Unloaded += AdminPage_Unloaded;
        }

        // Refreshes data when the user navigates to this page.
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await ViewModel.RefreshUsersAsync();
        }

        // Handles the click event for the user registration button.
        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(sender);
            ArgumentNullException.ThrowIfNull(e);
            if (_isDialogOpen) return;

            try
            {
                _isDialogOpen = true;
                var success = await _dialogService.ShowUserRegistrationDialogAsync();
                if (success)
                {
                    await ViewModel.RefreshUsersAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Dialog error: {ex.Message}");
            }
            finally
            {
                _isDialogOpen = false;
            }
        }

        // Clean up resources when the page is unloaded.
        private void AdminPage_Unloaded(object sender, RoutedEventArgs e)
        {
            ViewModel.Dispose();
        }

        // Handles the click event for the assign tasks button, executing the open assignment command for the user.
        private void AssignTasksButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement button && button.DataContext is UserViewModel userViewModel)
            {
                ViewModel.OpenAssignmentCommand.Execute(userViewModel);
            }
        }

        // Handles the click event for the delete user button, executing the delete user command for the user.
        private void DeleteUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement button && button.DataContext is UserViewModel userViewModel)
            {
                ViewModel.DeleteUserCommand.Execute(userViewModel);
            }
        }
    }
}