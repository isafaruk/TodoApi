using System.ComponentModel.DataAnnotations;
using TodoAPI.Entities;

namespace TodoAPI.DTOs
{
    public sealed class ChangeTodoStatusRequest
    {
        public bool IsCompleted { get; set; }
    }
}
