using TodoAPI.DTOs;
using TodoAPI.Entities;

namespace TodoAPI.Services
{
    public interface ITodoService
    {
        Task<List<TodoResponse>> GetAllAsync(bool? isCompleted, string? category, string? search, 
            string? sortBy, string? sortDirection, CancellationToken cancellationToken = default);

        Task<TodoResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<TodoResponse> CreateAsync(CreateTodoRequest request, CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(int id,UpdateTodoRequest request, CancellationToken cancellationToken = default);

        Task<bool> ChangeStatusAsync(int id, ChangeTodoStatusRequest request, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
