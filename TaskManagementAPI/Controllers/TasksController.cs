using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Controllers
{
    // Controller for managing tasks.
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController(ITaskService taskService) : ControllerBase
    {
        private readonly ITaskService _taskService = taskService;

        // GET api/tasks - Retrieves all tasks, optionally filtered by date range and with pagination.
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] int pageNumber = 1, 
                                                [FromQuery] int pageSize = 10)
        {
            if (!User.IsInRole("Admin"))
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                {
                    return Unauthorized();
                }
                var userTasks = await _taskService.GetTasksForUserAsync(userId, startDate ?? DateTime.MinValue, endDate ?? DateTime.MaxValue);
                return Ok(userTasks);
            }
            var tasks = await _taskService.GetAllTasksAsync(startDate, endDate, pageNumber, pageSize);
            return Ok(tasks);
        }

        // GET api/tasks/user/{userId} - Retrieves tasks for a specific user within a date range.
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetTasksForUser(int userId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId == null) return Unauthorized();
            if (User.IsInRole("Admin") || currentUserId == userId.ToString())
            {
                var tasks = await _taskService.GetTasksForUserAsync(userId, startDate, endDate);
                return Ok(tasks);
            }
            return Forbid();
        }

        // GET api/tasks/updated/{userId} - Gets tasks for a user updated after a certain date.
        [HttpGet("updated/{userId}")]
        public async Task<IActionResult> GetUpdatedTasksForUser(int userId, [FromQuery] DateTime lastCheckDate)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId == null) return Unauthorized();

            if (User.IsInRole("Admin") || currentUserId == userId.ToString())
            {
                var tasks = await _taskService.GetUpdatedTasksForUserAsync(userId, lastCheckDate);
                return Ok(tasks);
            }
            return Forbid();
        }

        // POST api/tasks - Creates a new task.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
        {
            var newId = await _taskService.AddTaskAsync(request);
            var newTask = await _taskService.GetTaskByIdAsync(newId);
            if (newTask == null)
            {
                return NotFound();
            }
            return CreatedAtAction(nameof(GetById), new { id = newId }, newTask);
        }

        // GET api/tasks/{id} - Retrieves a specific task by its ID.
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }

        // PUT api/tasks/{id} - Updates an existing task.
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest request)
        {
            if (id != request.Id) return BadRequest("ID mismatch");
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var success = await _taskService.UpdateTaskAsync(request);
            if (!success) return NotFound();
            return NoContent();
        }

        // DELETE api/tasks/{id} - Deletes a task by its ID.
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _taskService.DeleteTaskAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}