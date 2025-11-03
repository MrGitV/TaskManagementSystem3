using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagementAPI.Hubs;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Tests
{
    public class NotificationServiceTests
    {
        private readonly Mock<ILogger<NotificationService>> _loggerMock;
        private readonly Mock<IHubContext<NotificationHub>> _hubContextMock;
        private readonly NotificationService _notificationService;

        // Constructor to set up the mock logger, hub context, and service instance.
        public NotificationServiceTests()
        {
            _loggerMock = new Mock<ILogger<NotificationService>>();
            _hubContextMock = new Mock<IHubContext<NotificationHub>>();

            var mockClients = new Mock<IHubClients>();
            var mockClientProxy = new Mock<IClientProxy>();
            mockClients.Setup(clients => clients.Group(It.IsAny<string>())).Returns(mockClientProxy.Object);
            _hubContextMock.Setup(hub => hub.Clients).Returns(mockClients.Object);

            _notificationService = new NotificationService(_loggerMock.Object, _hubContextMock.Object);
        }

        [Fact]
        // Tests that the task assignment notification logs the correct message.
        public async Task SendTaskAssignedNotificationAsync_LogsCorrectMessage()
        {
            var userId = 123;
            var taskId = 456;
            var taskTitle = "Test Task Title";

            await _notificationService.SendTaskAssignedNotificationAsync(userId, taskId, taskTitle);

            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => (v.ToString() ?? "").Contains($"Sending task assignment notification to User ID: {userId}")),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        // Tests that the task update notification logs the correct message for an assigned user.
        public async Task SendTaskUpdatedNotificationAsync_WithAssignedUser_LogsCorrectMessage()
        {
            var taskId = 789;
            var taskTitle = "Updated Task";
            int? assignedUserId = 123;

            await _notificationService.SendTaskUpdatedNotificationAsync(taskId, taskTitle, assignedUserId);

            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => (v.ToString() ?? "").Contains($"Sending task update notification for Task ID: {taskId}")),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }
    }
}