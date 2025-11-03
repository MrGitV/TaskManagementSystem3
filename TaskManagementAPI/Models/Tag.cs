using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.Models
{
    // Represents a tag that can be applied to tasks.
    public class Tag
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<TaskTag> TaskTags { get; set; } = [];
    }
}