using TodoAPI.Entities;

namespace TodoAPI.DTOs
{
    public sealed record TodoResponse(
        int Id,
        string Title,
        string? Description,
        string? Category,
        TodoPriority Priority,
        DateTime? DueDate,
        bool IsCompleted,
        bool IsOverdue,
        string StatusLabel,
        DateTime CreatedAt,
        DateTime? CompletedAt);
}
