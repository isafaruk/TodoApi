using TodoAPI.Entities;

namespace TodoAPI.Repositories
{
    public interface ITodoRepository
    {
        Task<List<TodoItem>> GetAllAsync(bool? isCompleted, string? category, string? search, 
            string? sortBy, string? sortDirection, 
            CancellationToken cancellationToken = default);

        Task<TodoItem?> GetByIdAsync(int id,CancellationToken cancellationToken = default);

        Task AddAsync(TodoItem todoItem,CancellationToken cancellationToken = default);

        void Delete(TodoItem todoItem);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
