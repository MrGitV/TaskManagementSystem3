using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Linq;
using TaskManagementWinUI.UI.ViewModels;

namespace TaskManagementWinUI.UI.Views.Pages
{
    // The main container page with navigation.
    public sealed partial class MainPage : Page
    {
        public MainViewModel ViewModel { get; }

        // Initializes the main page.
        public MainPage()
        {
            InitializeComponent();
            ViewModel = App.ServiceProvider!.GetRequiredService<MainViewModel>();
            DataContext = ViewModel;
            Loaded += MainPage_Loaded;
        }

        // Executes actions when the page is fully loaded.
        private void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            ViewModel.UpdateUserRoleDependentProperties();
            var firstItem = NavView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault();
            if (firstItem != null)
            {
                NavView.SelectedItem = firstItem;
                NavigateToItem(firstItem);
            }
        }

        // Handles navigation when a NavigationView item is invoked by user click.
        private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            ArgumentNullException.ThrowIfNull(sender);
            if (args.InvokedItemContainer is NavigationViewItem item)
            {
                NavigateToItem(item);
            }
        }

        // Centralized navigation logic based on the item's tag.
        private void NavigateToItem(NavigationViewItem item)
        {
            if (item?.Tag is string tag)
            {
                Type? pageType = tag switch
                {
                    "Calendar" => typeof(CalendarPage),
                    "Admin" => typeof(AdminPage),
                    "TaskList" => typeof(TaskListPage),
                    _ => null
                };

                if (pageType != null && ContentFrame.CurrentSourcePageType != pageType)
                {
                    ContentFrame.Navigate(pageType);
                }
            }
        }
    }
}