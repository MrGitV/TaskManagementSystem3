using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;
using ApiTask = TaskManagementAPI.Models.Task;

namespace TaskManagementAPI.Services
{
    // Service for managing task-related operations.
    public class TaskService(AppDbContext context, INotificationService notificationService) : ITaskService
    {
        private readonly AppDbContext _context = context;
        private readonly INotificationService _notificationService = notificationService;

        // Gets all tasks, optionally filtered by date range, with pagination.
        public async Task<List<TaskResponse>> GetAllTasksAsync(DateTime? startDate, DateTime? endDate, int pageNumber, int pageSize)
        {
            var query = _context.Tasks.AsNoTracking();

            if (startDate.HasValue)
            {
                query = query.Where(t => t.DueDate.Date >= startDate.Value.Date);
            }
            if (endDate.HasValue)
            {
                query = query.Where(t => t.DueDate.Date <= endDate.Value.Date);
            }

            return await query
                .Include(t => t.AssignedToUser)
                .Include(t => t.TaskTags)
                    .ThenInclude(tt => tt.Tag)
                .OrderBy(t => t.DueDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(t => ToTaskResponse(t))
                .ToListAsync();
        }

        // Gets all tasks assigned to a specific user within a date range.
        public async Task<List<TaskResponse>> GetTasksForUserAsync(int userId, DateTime startDate, DateTime endDate)
        {
            // Implementation remains the same.
            return await _context.Tasks
                .AsNoTracking()
                .Where(t => t.AssignedToUserId == userId && t.DueDate.Date >= startDate.Date && t.DueDate.Date <= endDate.Date)
                .Include(t => t.AssignedToUser)
                .Include(t => t.TaskTags)
                    .ThenInclude(tt => tt.Tag)
                .Select(t => ToTaskResponse(t))
                .ToListAsync();
        }

        // Gets tasks for a user that have been modified since the last check date.
        public async Task<List<TaskResponse>> GetUpdatedTasksForUserAsync(int userId, DateTime lastCheckDate)
        {
            return await _context.Tasks
                .AsNoTracking()
                .Where(t => t.AssignedToUserId == userId && t.LastModified > lastCheckDate)
                .Include(t => t.AssignedToUser)
                .Include(t => t.TaskTags)
                    .ThenInclude(tt => tt.Tag)
                .Select(t => ToTaskResponse(t))
                .ToListAsync();
        }

        // Gets a single task by its ID.
        public async Task<TaskResponse?> GetTaskByIdAsync(int taskId)
        {
            var task = await _context.Tasks
                .AsNoTracking()
                .Include(t => t.AssignedToUser)
                .Include(t => t.TaskTags)
                    .ThenInclude(tt => tt.Tag)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            return task == null ? null : ToTaskResponse(task);
        }

        // Updates an existing task and sends notifications if the assignee changes.
        public async Task<bool> UpdateTaskAsync(UpdateTaskRequest request)
        {
            var task = await _context.Tasks
                .Include(t => t.TaskTags)
                .FirstOrDefaultAsync(t => t.Id == request.Id);

            if (task == null) return false;

            var originalAssignedUserId = task.AssignedToUserId;

            task.Title = request.Title;
            task.Description = request.Description;
            task.DueDate = request.DueDate;
            task.Status = request.Status;
            task.AssignedToUserId = request.AssignedToUserId;
            task.ProjectId = request.ProjectId;
            task.LastModified = DateTime.UtcNow;

            await UpdateTaskTagsAsync(task, request.Tags);

            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                if (task.AssignedToUserId.HasValue && task.AssignedToUserId != originalAssignedUserId)
                {
                    await _notificationService.SendTaskAssignedNotificationAsync(task.AssignedToUserId.Value, task.Id, task.Title ?? string.Empty);
                }
                await _notificationService.SendTaskUpdatedNotificationAsync(task.Id, task.Title ?? string.Empty, task.AssignedToUserId);
            }

            return result;
        }

        // Adds a new task and sends a notification if it's assigned to a user.
        public async Task<int> AddTaskAsync(CreateTaskRequest request)
        {
            var task = new ApiTask
            {
                Title = request.Title,
                Description = request.Description,
                CreationDate = DateTime.UtcNow,
                DueDate = request.DueDate,
                Status = request.Status,
                AssignedToUserId = request.AssignedToUserId,
                ProjectId = request.ProjectId,
                LastModified = DateTime.UtcNow
            };

            await UpdateTaskTagsAsync(task, request.Tags);

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            if (task.AssignedToUserId.HasValue)
            {
                await _notificationService.SendTaskAssignedNotificationAsync(task.AssignedToUserId.Value, task.Id, task.Title ?? string.Empty);
            }

            return task.Id;
        }

        // Deletes a task by its ID.
        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null) return false;
            _context.Tasks.Remove(task);
            return await _context.SaveChangesAsync() > 0;
        }

        // Helper method to manage the many-to-many relationship between tasks and tags.
        private async System.Threading.Tasks.Task UpdateTaskTagsAsync(ApiTask task, List<string> tagNames)
        {
            task.TaskTags ??= [];
            task.TaskTags.Clear();

            var distinctTagNames = tagNames?.Distinct().ToList() ?? [];
            if (distinctTagNames.Count == 0) return;

            var existingTags = await _context.Tags
                .Where(t => distinctTagNames.Contains(t.Name))
                .ToDictionaryAsync(t => t.Name);

            foreach (var tagName in distinctTagNames)
            {
                if (!existingTags.TryGetValue(tagName, out var tag))
                {
                    tag = new Tag { Name = tagName };
                }
                task.TaskTags.Add(new TaskTag { Task = task, Tag = tag });
            }
        }

        // Maps a Task entity to a TaskResponse DTO.
        private static TaskResponse ToTaskResponse(ApiTask task)
        {
            return new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                CreationDate = task.CreationDate,
                DueDate = task.DueDate,
                Status = task.Status,
                AssignedToUserId = task.AssignedToUserId,
                ProjectId = task.ProjectId,
                Tags = [.. task.TaskTags.Where(tt => tt.Tag != null).Select(tt => tt.Tag!.Name)],
                AssignedToUser = task.AssignedToUser == null ? null : new UserResponse
                {
                    Id = task.AssignedToUser.Id,
                    FullName = task.AssignedToUser.FullName,
                    Username = task.AssignedToUser.Username
                }
            };
        }
    }
}