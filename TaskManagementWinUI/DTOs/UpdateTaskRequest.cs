using System;
using System.Collections.Generic;

namespace TaskManagementWinUI.DTOs
{
    // Represents the request payload for updating an existing task.
    public class UpdateTaskRequest
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public TaskStatus Status { get; set; }
        public int? AssignedToUserId { get; set; }
        public int ProjectId { get; set; }
        public List<string> Tags { get; set; } = [];
    }
}