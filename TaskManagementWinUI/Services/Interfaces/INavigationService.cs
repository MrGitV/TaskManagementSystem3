using Microsoft.UI.Xaml.Controls;
using System;

namespace TaskManagementWinUI.Services.Interfaces
{
    // Defines the contract for a navigation service.
    public interface INavigationService
    {
        void Initialize(Frame frame);
        void NavigateTo(Type pageType, object? parameter = null);
        void GoBack();
    }
}