namespace TaskManagementWinUI.UI.ViewModels.Dialogs
{
    // ViewModel for a confirmation dialog window.
    public partial class ConfirmationDialogViewModel(string title, string message, string yesButtonText = "Yes", string noButtonText = "No") : ViewModelBase
    {
        public string Title { get; } = title;
        public string Message { get; } = message;
        public string YesButtonText { get; } = yesButtonText;
        public string NoButtonText { get; } = noButtonText;
    }
}