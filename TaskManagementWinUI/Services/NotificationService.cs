using CommunityToolkit.WinUI.Notifications;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;
using TaskManagementWinUI.Services.Interfaces;

namespace TaskManagementWinUI.Services
{
    // A service to handle SignalR connection and display toast notifications.
    public class NotificationService
    {
        private readonly HubConnection _hubConnection;
        private readonly IAuthService _authService;

        public event Action<string, string>? OnNotificationReceived;

        // Initializes the service and sets up the SignalR connection.
        public NotificationService(IAuthService authService)
        {
            _authService = authService;
            var hubUrl = $"{App.ApiBaseUrl}/notificationHub";

            _hubConnection = new HubConnectionBuilder()
                .WithUrl(hubUrl)
                .WithAutomaticReconnect()
                .Build();

            _hubConnection.On<string, string>("ReceiveTaskNotification", (taskTitle, message) =>
            {
                NotificationService.ShowToastNotification(taskTitle, message);
                OnNotificationReceived?.Invoke(taskTitle, message);
            });
        }

        // Connects to the SignalR hub and joins the user-specific group.
        public async Task ConnectAsync()
        {
            if (_hubConnection.State == HubConnectionState.Disconnected)
            {
                try
                {
                    await _hubConnection.StartAsync();
                    var userId = _authService.CurrentUserId;
                    if (userId.HasValue)
                    {
                        await _hubConnection.InvokeAsync("JoinUserGroup", userId.Value.ToString());
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error connecting to SignalR Hub: {ex.Message}");
                }
            }
        }

        // Disconnects from the SignalR hub.
        public async Task DisconnectAsync()
        {
            if (_hubConnection.State == HubConnectionState.Connected)
            {
                await _hubConnection.StopAsync();
            }
        }

        // Displays a toast notification with the task title and a message.
        public static void ShowToastNotification(string title, string message)
        {
            new ToastContentBuilder()
                .AddText(title)
                .AddText(message)
                .Show();
        }

        // Shows notifications for a list of tasks, e.g., on application startup.
        public static void ShowStartupTaskNotifications(System.Collections.Generic.IEnumerable<TaskDto> tasks)
        {
            foreach (var task in tasks)
            {
                var message = $"Appointed: {task.CreationDate:g}";
                NotificationService.ShowToastNotification(task.Title ?? "New task", message);
            }
        }
    }
}