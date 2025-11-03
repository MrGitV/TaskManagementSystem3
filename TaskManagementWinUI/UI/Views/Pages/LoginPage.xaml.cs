using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System.Globalization;
using System.Linq;
using TaskManagementWinUI.Infrastructure.Localization;
using TaskManagementWinUI.UI.ViewModels;

namespace TaskManagementWinUI.UI.Views.Pages
{
    // A page for user authentication.
    public sealed partial class LoginPage : Page
    {
        public LoginViewModel ViewModel { get; }

        // Initializes the LoginPage.
        public LoginPage()
        {
            InitializeComponent();
            ViewModel = App.ServiceProvider!.GetRequiredService<LoginViewModel>();
        }

        // This method is called every time the page is loaded
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (TranslationSource.Instance.CurrentCulture.TwoLetterISOLanguageName == "ru")
            {
                LanguageComboBox.SelectedIndex = 1;
            }
            else
            {
                LanguageComboBox.SelectedIndex = 0;
            }
        }

        // Handles the selection change for the language combo box.
        private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            System.ArgumentNullException.ThrowIfNull(sender);
            if (e.AddedItems.FirstOrDefault() is ComboBoxItem { Tag: string cultureTag } &&
                TranslationSource.Instance.CurrentCulture.TwoLetterISOLanguageName != cultureTag)
            {
                TranslationSource.Instance.CurrentCulture = new CultureInfo(cultureTag);
                if (App.MainWindow?.Content is Frame rootFrame)
                {
                    rootFrame.Navigate(typeof(LoginPage));
                }
            }
        }

        // Handles the click event for the exit button.
        private void ExitButton_Click(object _, RoutedEventArgs __)
        {
            Application.Current.Exit();
        }
    }
}