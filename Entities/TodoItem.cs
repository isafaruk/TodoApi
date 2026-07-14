using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoAPI.Entities
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TodoPriority Priority { get; set; } = TodoPriority.Medium;
        public DateTime? DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; } 
        public DateTime? CompletedAt { get; set; }
        public string? Category { get; set; }

        [NotMapped]
        public bool IsOverdue => !IsCompleted && DueDate.HasValue && DueDate.Value < DateTime.Now;
    }
}
