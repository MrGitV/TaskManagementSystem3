using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;

namespace TaskManagementWinUI.Services.Interfaces
{
    // Defines the contract for a service that manages tasks and comments.
    public interface ITaskService
    {
        Task<List<TaskDto>> GetAllTasksAsync(int pageNumber = 1, int pageSize = 100);
        Task<List<TaskDto>> GetAllTasksForDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<TaskDto>> GetTasksForUserAsync(string userId, DateTime startDate, DateTime endDate);
        Task<List<TaskDto>> GetUpdatedTasksForUserAsync(string userId, DateTime lastCheckDate);
        Task UpdateTaskAsync(UpdateTaskRequest task);
        Task<int> AddTaskAsync(CreateTaskRequest task);
        Task<bool> DeleteTaskAsync(int taskId);
        Task AddCommentAsync(CreateCommentRequest comment);
        Task<List<CommentDto>> GetCommentsForTaskAsync(int taskId);
    }
}