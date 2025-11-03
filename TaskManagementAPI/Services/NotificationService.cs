using Microsoft.AspNetCore.SignalR;
using TaskManagementAPI.Hubs;

namespace TaskManagementAPI.Services
{
    // A notification service that sends real-time messages using SignalR.
    public class NotificationService(ILogger<NotificationService> logger, IHubContext<NotificationHub> hubContext) : INotificationService
    {
        private readonly ILogger<NotificationService> _logger = logger;
        private readonly IHubContext<NotificationHub> _hubContext = hubContext;

        // Sends a notification to a specific user when a task is assigned to them.
        public async Task SendTaskAssignedNotificationAsync(int userId, int taskId, string taskTitle)
        {
            var message = $"You have been assigned a new task: '{taskTitle}'";
            _logger.LogInformation("Sending task assignment notification to User ID: {userId}. Task: '{taskTitle}' (ID: {taskId})", userId, taskTitle, taskId);

            // Send a message to the client group corresponding to the user ID.
            await _hubContext.Clients.Group(userId.ToString()).SendAsync("ReceiveTaskNotification", taskTitle, message);
        }

        // Sends a notification when a task is updated.
        public async Task SendTaskUpdatedNotificationAsync(int taskId, string taskTitle, int? assignedUserId)
        {
            var message = $"The task '{taskTitle}' has been updated.";
            _logger.LogInformation("Sending task update notification for Task ID: {taskId}. Assigned to User ID: {userId}", taskId, assignedUserId?.ToString() ?? "unassigned");

            if (assignedUserId.HasValue)
            {
                await _hubContext.Clients.Group(assignedUserId.Value.ToString()).SendAsync("ReceiveTaskNotification", taskTitle, message);
            }
        }
    }
}