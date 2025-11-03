using TaskManagementWinUI.DTOs;

namespace TaskManagementWinUI.UI.ViewModels
{
    // A wrapper for the UserDto model for UI display purposes, supporting data binding notifications.
    public partial class UserViewModel(UserDto user) : ViewModelBase
    {
        // Holds the underlying data transfer object.
        public UserDto UserData { get; } = user;

        public int Id => UserData.Id;
        public string? Username => UserData.Username;
        public string? FullName => UserData.FullName;
        public int TaskCount => UserData.TaskCount;
    }
}