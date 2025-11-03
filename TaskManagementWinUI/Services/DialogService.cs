using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;
using TaskManagementWinUI.Infrastructure.Localization;
using TaskManagementWinUI.Services.Interfaces;
using TaskManagementWinUI.UI.ViewModels.Dialogs;
using TaskManagementWinUI.UI.Views.Dialogs;

namespace TaskManagementWinUI.Services
{
    // Provides an implementation for showing various ContentDialogs in a WinUI application.
    public class DialogService : IDialogService
    {
        private static XamlRoot GetXamlRoot() => App.MainWindow!.Content.XamlRoot;
        private ContentDialog? _currentDialog;

        // Shows a simple message dialog with a title and content.
        public async Task ShowMessageDialogAsync(string title, string content)
        {
            if (_currentDialog != null)
            {
                _currentDialog.Hide();
                _currentDialog = null;
            }

            var dialog = new ContentDialog
            {
                Title = title,
                Content = content,
                CloseButtonText = "OK",
                XamlRoot = GetXamlRoot()
            };

            _currentDialog = dialog;
            await dialog.ShowAsync();
            _currentDialog = null;
        }

        // Shows a confirmation dialog with Yes/No buttons.
        public async Task<bool> ShowConfirmationDialogAsync(string title, string content)
        {
            if (_currentDialog != null)
            {
                _currentDialog.Hide();
                _currentDialog = null;
            }

            var yesButtonText = TranslationSource.Instance["YesButton"];
            var noButtonText = TranslationSource.Instance["NoButton"];

            var vm = new ConfirmationDialogViewModel(title, content, yesButtonText, noButtonText);
            var dialog = new ConfirmationDialog(vm) { XamlRoot = GetXamlRoot() };

            _currentDialog = dialog;
            var result = await dialog.ShowAsync();
            _currentDialog = null;

            return result == ContentDialogResult.Primary;
        }

        // Shows the dialog for registering a new user.
        public async Task<bool> ShowUserRegistrationDialogAsync()
        {
            if (_currentDialog != null)
            {
                _currentDialog.Hide();
                _currentDialog = null;
            }

            var viewModel = App.ServiceProvider!.GetRequiredService<UserRegistrationViewModel>();
            var dialog = new UserRegistrationDialog(viewModel) { XamlRoot = GetXamlRoot() };

            _currentDialog = dialog;
            var result = await dialog.ShowAsync();
            _currentDialog = null;

            return result == ContentDialogResult.Primary;
        }

        // Shows the dialog for viewing and editing task details (for admins).
        public async Task<bool> ShowTaskDetailsDialogAsync(DateTime date, IEnumerable<TaskDto> tasks)
        {
            if (_currentDialog != null)
            {
                _currentDialog.Hide();
                _currentDialog = null;
            }

            var viewModel = new TaskDetailsViewModel(
                date,
                tasks,
                App.ServiceProvider!.GetRequiredService<ITaskService>(),
                App.ServiceProvider!.GetRequiredService<IUserService>()
            );
            var dialog = new TaskDetailsDialog(viewModel) { XamlRoot = GetXamlRoot() };

            _currentDialog = dialog;
            await dialog.ShowAsync();
            _currentDialog = null;

            return dialog.IsDataChanged;
        }

        // Shows the dialog for viewing assigned tasks (for regular users).
        public async Task<bool> ShowUserTaskViewDialogAsync(IEnumerable<TaskDto> tasks)
        {
            if (_currentDialog != null)
            {
                _currentDialog.Hide();
                _currentDialog = null;
            }

            var viewModel = new UserTaskViewViewModel(tasks, App.ServiceProvider!.GetRequiredService<ITaskService>());
            var dialog = new UserTaskViewDialog(viewModel) { XamlRoot = GetXamlRoot() };

            _currentDialog = dialog;
            await dialog.ShowAsync();
            _currentDialog = null;

            return true;
        }

        // Shows the dialog for assigning tasks to a user.
        public async Task<bool> ShowTaskAssignmentDialogAsync(UserDto user)
        {
            if (_currentDialog != null)
            {
                _currentDialog.Hide();
                _currentDialog = null;
            }

            var viewModel = new TaskAssignmentViewModel(user, App.ServiceProvider!.GetRequiredService<ITaskService>());
            await viewModel.LoadTasksAsync();
            var dialog = new TaskAssignmentDialog(viewModel) { XamlRoot = GetXamlRoot() };

            _currentDialog = dialog;
            var result = await dialog.ShowAsync();
            _currentDialog = null;

            return result == ContentDialogResult.Primary;
        }
    }
}