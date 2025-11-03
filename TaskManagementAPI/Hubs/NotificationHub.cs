using Microsoft.AspNetCore.SignalR;

namespace TaskManagementAPI.Hubs
{
    // SignalR hub for handling real-time notification connections.
    public class NotificationHub : Hub
    {
        // Allows a client to join a group named after their user ID.
        public async Task JoinUserGroup(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        }
    }
}