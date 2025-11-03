using Microsoft.UI.Xaml.Controls;
using TaskManagementWinUI.UI.ViewModels.Dialogs;

namespace TaskManagementWinUI.UI.Views.Dialogs
{
    public sealed partial class UserTaskViewDialog : ContentDialog
    {
        public UserTaskViewViewModel ViewModel { get; }

        public UserTaskViewDialog(UserTaskViewViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = ViewModel;
        }
    }
}