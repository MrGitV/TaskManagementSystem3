namespace TaskManagementAPI.Models
{
    // Represents the join entity for the many-to-many relationship between Task and Tag.
    public class TaskTag
    {
        public int TaskId { get; set; }
        public virtual Task? Task { get; set; }

        public int TagId { get; set; }
        public virtual Tag? Tag { get; set; }
    }
}