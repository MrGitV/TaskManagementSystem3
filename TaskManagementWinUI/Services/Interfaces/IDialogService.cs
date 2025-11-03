using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;

namespace TaskManagementWinUI.Services.Interfaces
{
    // Defines a contract for a service that shows dialogs to the user.
    public interface IDialogService
    {
        Task ShowMessageDialogAsync(string title, string content);
        Task<bool> ShowConfirmationDialogAsync(string title, string content);
        Task<bool> ShowUserRegistrationDialogAsync();
        Task<bool> ShowTaskDetailsDialogAsync(DateTime date, IEnumerable<TaskDto> tasks);
        Task<bool> ShowUserTaskViewDialogAsync(IEnumerable<TaskDto> tasks);
        Task<bool> ShowTaskAssignmentDialogAsync(UserDto user);
    }
}