using Microsoft.UI.Xaml.Controls;
using TaskManagementWinUI.UI.ViewModels.Dialogs;

namespace TaskManagementWinUI.UI.Views.Dialogs
{
    // Dialog for registering a new user.
    public sealed partial class UserRegistrationDialog : ContentDialog
    {
        // Gets the ViewModel for this dialog.
        public UserRegistrationViewModel ViewModel { get; }

        // Initializes the dialog.
        public UserRegistrationDialog(UserRegistrationViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
        }

        // Handles the primary button click event to perform registration.
        private async void UserRegistrationDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            System.ArgumentNullException.ThrowIfNull(sender);
            var deferral = args.GetDeferral();
            bool success = await ViewModel.RegisterUserAsync();
            if (!success)
            {
                args.Cancel = true;
            }
            deferral.Complete();
        }
    }
}