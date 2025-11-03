using Microsoft.UI.Xaml.Controls;
using TaskManagementWinUI.UI.ViewModels.Dialogs;

namespace TaskManagementWinUI.UI.Views.Dialogs
{
    // A dialog for user confirmation prompts.
    public sealed partial class ConfirmationDialog : ContentDialog
    {
        // Gets the ViewModel associated with this dialog.
        public ConfirmationDialogViewModel ViewModel { get; }

        // Initializes the confirmation dialog.
        public ConfirmationDialog(ConfirmationDialogViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = ViewModel;
        }
    }
}