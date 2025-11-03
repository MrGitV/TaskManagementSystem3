namespace TaskManagementAPI.Services
{
    // Interface for a notification service.
    public interface INotificationService
    {
        Task SendTaskAssignedNotificationAsync(int userId, int taskId, string taskTitle);
        Task SendTaskUpdatedNotificationAsync(int taskId, string taskTitle, int? assignedUserId);
    }
}