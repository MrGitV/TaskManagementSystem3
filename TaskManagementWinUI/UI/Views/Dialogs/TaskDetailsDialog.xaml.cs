using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using TaskManagementWinUI.Infrastructure.Localization;
using TaskManagementWinUI.Services.Interfaces;
using TaskManagementWinUI.UI.ViewModels.Dialogs;

namespace TaskManagementWinUI.UI.Views.Dialogs
{
    // Code-behind for the task details dialog.
    public sealed partial class TaskDetailsDialog : ContentDialog
    {
        public TaskDetailsViewModel ViewModel { get; }
        private readonly IDialogService _dialogService;

        public bool IsDataChanged { get; private set; } = false;

        public TaskDetailsDialog(TaskDetailsViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            _dialogService = App.ServiceProvider!.GetRequiredService<IDialogService>();
        }

        // Handles the primary (Save) button click.
        private async void TaskDetailsDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            var deferral = args.GetDeferral();
            await ViewModel.SaveTaskAsync();
            IsDataChanged = true;
            deferral.Complete();
        }

        // Handles the delete button click to show a confirmation dialog.
        private async void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (ViewModel.SelectedTask == null) return;

            var message = string.Format(TranslationSource.Instance["ConfirmDeleteTaskMessage"], ViewModel.SelectedTask.Title);
            var title = TranslationSource.Instance["ConfirmDeletionCaption"];
            var confirmed = await _dialogService.ShowConfirmationDialogAsync(title, message);

            if (confirmed)
            {
                if (await ViewModel.DeleteTaskAsync())
                {
                    IsDataChanged = true;
                    Hide();
                }
            }
        }
    }
}