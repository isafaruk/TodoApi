using System.ComponentModel.DataAnnotations;
using TodoAPI.Entities;

namespace TodoAPI.DTOs
{
    public class CreateTodoRequest
    {
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [MaxLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir.")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        public DateTime? DueDate { get; set; }

        public TodoPriority Priority { get; set; } = TodoPriority.Medium;
    }
}
