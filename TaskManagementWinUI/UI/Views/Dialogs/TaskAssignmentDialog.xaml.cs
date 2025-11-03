using Microsoft.UI.Xaml.Controls;
using TaskManagementWinUI.UI.ViewModels.Dialogs;

namespace TaskManagementWinUI.UI.Views.Dialogs
{
    // Dialog for assigning tasks to a user.
    public sealed partial class TaskAssignmentDialog : ContentDialog
    {
        // Gets the ViewModel for this dialog.
        public TaskAssignmentViewModel ViewModel { get; }

        // Initializes the dialog.
        public TaskAssignmentDialog(TaskAssignmentViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
        }

        // Handles the primary button click to save assignments.
        private async void TaskAssignmentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            System.ArgumentNullException.ThrowIfNull(sender);
            var deferral = args.GetDeferral();
            await ViewModel.SaveAssignments();
            deferral.Complete();
        }
    }
}