using Microsoft.UI.Xaml.Controls;
using System;
using TaskManagementWinUI.Services.Interfaces;

namespace TaskManagementWinUI.Services
{
    // Service to handle page navigation within the main frame.
    public class NavigationService : INavigationService
    {
        private Frame? _frame;

        // Sets the main navigation frame for the application.
        public void Initialize(Frame frame)
        {
            _frame = frame;
        }

        // Navigates to a specific page type.
        public void NavigateTo(Type pageType, object? parameter = null)
        {
            if (_frame != null && _frame.CurrentSourcePageType != pageType)
            {
                _frame.Navigate(pageType, parameter);
            }
        }

        // Navigates to the previous page in the back stack.
        public void GoBack()
        {
            if (_frame?.CanGoBack ?? false)
            {
                _frame.GoBack();
            }
        }
    }
}