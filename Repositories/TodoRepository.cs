using Microsoft.EntityFrameworkCore;
using TodoAPI.Data;
using TodoAPI.Entities;

namespace TodoAPI.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly ApplicationDbContext _context;

        public TodoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TodoItem>> GetAllAsync(bool? isCompleted, string? category, string? search, string? sortBy, string? sortDirection,
            CancellationToken cancellationToken = default)
        {
            var query = _context.TodoItems
                .AsNoTracking()
                .AsQueryable();

            if (isCompleted.HasValue)
            {
                query = query.Where(todo => todo.IsCompleted == isCompleted.Value);
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                var normalizedCategory = category.Trim();

                query = query.Where(todo => todo.Category != null && todo.Category == normalizedCategory);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var normalizedSearch = search.Trim();

                query = query.Where(todo => todo.Title.Contains(normalizedSearch) ||
                    (
                        todo.Description != null && todo.Description.Contains(normalizedSearch)
                    ));
            }

            var descending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);

            query = sortBy?.Trim().ToLowerInvariant() switch
            {
                "title" => descending
                    ? query.OrderByDescending(todo => todo.Title)
                    : query.OrderBy(todo => todo.Title),

                "priority" => descending
                    ? query.OrderByDescending(todo => todo.Priority)
                    : query.OrderBy(todo => todo.Priority),

                "createdat" => descending
                    ? query.OrderByDescending(todo => todo.CreatedAt)
                    : query.OrderBy(todo => todo.CreatedAt),

                "category" => descending
                    ? query.OrderByDescending(todo => todo.Category)
                    : query.OrderBy(todo => todo.Category),

                "duedate" => descending
                    ? query.OrderByDescending(todo => todo.DueDate)
                    : query.OrderBy(todo => todo.DueDate),

                _ => query
                    .OrderBy(todo => todo.IsCompleted)
                    .ThenBy(todo => todo.DueDate == null)
                    .ThenBy(todo => todo.DueDate)
                    .ThenByDescending(todo => todo.Priority)
            };

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<TodoItem?> GetByIdAsync(int id,CancellationToken cancellationToken = default)
        {
            return await _context.TodoItems.FirstOrDefaultAsync(todo => todo.Id == id, cancellationToken);
        }

        public async Task AddAsync(TodoItem todoItem,CancellationToken cancellationToken = default)
        {
            await _context.TodoItems.AddAsync(todoItem,cancellationToken);
        }

        public void Delete(TodoItem todoItem)
        {
            _context.TodoItems.Remove(todoItem);
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

    }
}
