using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;
using TaskManagementAPI.Services;
using ApiTask = TaskManagementAPI.Models.Task;
using Task = System.Threading.Tasks.Task;

namespace TaskManagementAPI.Tests
{
    public class TaskServiceTests
    {
        private readonly Mock<AppDbContext> _dbContextMock;
        private readonly Mock<INotificationService> _notificationServiceMock;
        private readonly TaskService _taskService;

        // Constructor to set up the mock context and service instance.
        public TaskServiceTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TaskTestDb")
                .Options;
            _dbContextMock = new Mock<AppDbContext>(options);
            _notificationServiceMock = new Mock<INotificationService>();
            _dbContextMock.Setup(c => c.Tags).ReturnsDbSet([]);
            _dbContextMock.Setup(c => c.TaskTags).ReturnsDbSet([]);
            _taskService = new TaskService(_dbContextMock.Object, _notificationServiceMock.Object);
        }

        [Fact]
        // Tests retrieving all tasks.
        public async Task GetAllTasksAsync_ReturnsAllTasks()
        {
            var tasks = new List<ApiTask> { new() { Id = 1, TaskTags = [] }, new() { Id = 2, TaskTags = [] } };
            _dbContextMock.Setup(c => c.Tasks).ReturnsDbSet(tasks);
            var result = await _taskService.GetAllTasksAsync(null, null, 1, 10);
            Assert.Equal(2, result.Count);
        }

        // Tests that GetTasksForUserAsync correctly filters by date range for the calendar.
        [Fact]
        public async Task GetTasksForUserAsync_ReturnsTasksWithinDateRange()
        {
            var tasks = new List<ApiTask>
            {
                new() { Id = 1, AssignedToUserId = 1, DueDate = new DateTime(2025, 10, 15), TaskTags = [] },
                new() { Id = 2, AssignedToUserId = 1, DueDate = new DateTime(2025, 10, 5), TaskTags = [] },
                new() { Id = 3, AssignedToUserId = 2, DueDate = new DateTime(2025, 10, 20), TaskTags = [] },
                new() { Id = 4, AssignedToUserId = 1, DueDate = new DateTime(2025, 10, 25), TaskTags = [] }
            };
            _dbContextMock.Setup(c => c.Tasks).ReturnsDbSet(tasks);

            var result = await _taskService.GetTasksForUserAsync(1, new DateTime(2025, 10, 10), new DateTime(2025, 10, 30));

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Contains(result, t => t.Id == 1);
            Assert.Contains(result, t => t.Id == 4);
        }

        // Tests that the new method for notifications correctly returns only modified tasks.
        [Fact]
        public async Task GetUpdatedTasksForUserAsync_ReturnsModifiedTasks()
        {
            var lastCheckDate = new DateTime(2025, 11, 1, 10, 0, 0, DateTimeKind.Utc);
            var tasks = new List<ApiTask>
            {
                new() { Id = 1, AssignedToUserId = 1, LastModified = lastCheckDate.AddHours(1), TaskTags = [] },
                new() { Id = 2, AssignedToUserId = 1, LastModified = lastCheckDate.AddHours(-1), TaskTags = [] },
                new() { Id = 3, AssignedToUserId = 2, LastModified = lastCheckDate.AddHours(2), TaskTags = [] },
                new() { Id = 4, AssignedToUserId = 1, LastModified = lastCheckDate.AddMinutes(30), TaskTags = [] },
            };
            _dbContextMock.Setup(c => c.Tasks).ReturnsDbSet(tasks);

            var result = await _taskService.GetUpdatedTasksForUserAsync(1, lastCheckDate);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Contains(result, t => t.Id == 1);
            Assert.Contains(result, t => t.Id == 4);
        }

        // Tests that the new method for notifications returns an empty list if no tasks were updated.
        [Fact]
        public async Task GetUpdatedTasksForUserAsync_ReturnsEmptyList_WhenNoModifiedTasks()
        {
            var lastCheckDate = new DateTime(2025, 11, 1, 12, 0, 0, DateTimeKind.Utc);
            var tasks = new List<ApiTask>
            {
                new() { Id = 1, AssignedToUserId = 1, LastModified = lastCheckDate.AddHours(-2), TaskTags = [] },
                new() { Id = 2, AssignedToUserId = 1, LastModified = lastCheckDate.AddMinutes(-10), TaskTags = [] }
            };
            _dbContextMock.Setup(c => c.Tasks).ReturnsDbSet(tasks);

            var result = await _taskService.GetUpdatedTasksForUserAsync(1, lastCheckDate);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        // Tests successful creation of a new task with tags.
        [Fact]
        public async Task AddTaskAsync_WithTags_CreatesTaskAndTags()
        {
            var tasks = new List<ApiTask>();
            var tags = new List<Tag>();
            ApiTask? addedTask = null;
            _dbContextMock.Setup(c => c.Tasks).ReturnsDbSet(tasks);
            _dbContextMock.Setup(c => c.Tags).ReturnsDbSet(tags);
            _dbContextMock.Setup(c => c.Tasks.Add(It.IsAny<ApiTask>())).Callback<ApiTask>(task => addedTask = task);
            _dbContextMock.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            var request = new CreateTaskRequest { Title = "New Task With Tags", ProjectId = 1, Tags = ["urgent", "backend"] };
            var newId = await _taskService.AddTaskAsync(request);

            _dbContextMock.Verify(m => m.Tasks.Add(It.IsAny<ApiTask>()), Times.Once());
            Assert.NotNull(addedTask);
            Assert.Equal("New Task With Tags", addedTask.Title);
            Assert.Equal(2, addedTask.TaskTags.Count);
        }

        [Fact]
        // Tests that a task's properties and tags are correctly updated.
        public async Task UpdateTaskAsync_UpdatesTagsCorrectly()
        {
            var existingTag = new Tag { Id = 1, Name = "existing" };
            var taskInDb = new ApiTask { Id = 1, Title = "Old Title", TaskTags = [new() { Tag = existingTag }] };
            var tasks = new List<ApiTask> { taskInDb };
            var tags = new List<Tag> { existingTag };

            _dbContextMock.Setup(c => c.Tasks).ReturnsDbSet(tasks);
            _dbContextMock.Setup(c => c.Tags).ReturnsDbSet(tags);
            _dbContextMock.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            var request = new UpdateTaskRequest { Id = 1, Title = "New Title", ProjectId = 1, Tags = ["new", "another"] };

            var result = await _taskService.UpdateTaskAsync(request);

            Assert.True(result);
            Assert.Equal("New Title", taskInDb.Title);
            Assert.Equal(2, taskInDb.TaskTags.Count);
            Assert.Contains(taskInDb.TaskTags, tt => tt.Tag != null && tt.Tag.Name == "new");
        }

        [Fact]
        // Tests fetching a single task by its ID includes tags.
        public async Task GetTaskByIdAsync_ReturnsTaskWithTags_WhenTaskExists()
        {
            var tasks = new List<ApiTask>
            {
                new()
                {
                    Id = 1, Title = "Found Task",
                    TaskTags =
                    [
                        new() { Tag = new Tag { Name = "tag1" } },
                        new() { Tag = new Tag { Name = "tag2" } }
                    ]
                }
            };
            _dbContextMock.Setup(c => c.Tasks).ReturnsDbSet(tasks);
            var result = await _taskService.GetTaskByIdAsync(1);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(2, result.Tags.Count);
            Assert.Contains("tag1", result.Tags);
        }

        [Fact]
        // Tests that assigning a task triggers a notification.
        public async Task UpdateTaskAsync_WhenAssigningUser_SendsNotification()
        {
            var taskInDb = new ApiTask { Id = 1, Title = "Task to Assign", AssignedToUserId = null, TaskTags = [] };
            var tasks = new List<ApiTask> { taskInDb };
            _dbContextMock.Setup(c => c.Tasks).ReturnsDbSet(tasks);
            _dbContextMock.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            var request = new UpdateTaskRequest { Id = 1, Title = "Task to Assign", AssignedToUserId = 123, ProjectId = 1, Tags = [] };

            await _taskService.UpdateTaskAsync(request);

            _notificationServiceMock.Verify(
                n => n.SendTaskAssignedNotificationAsync(123, 1, "Task to Assign"),
                Times.Once);

            _notificationServiceMock.Verify(
               n => n.SendTaskUpdatedNotificationAsync(1, "Task to Assign", 123),
               Times.Once);
        }
    }
}