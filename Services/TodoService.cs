using TodoAPI.DTOs;
using TodoAPI.Entities;
using TodoAPI.Repositories;

namespace TodoAPI.Services
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _todoRepository;

        public TodoService(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public async Task<List<TodoResponse>> GetAllAsync(bool? isCompleted, string? category, string? search, 
            string? sortBy, string? sortDirection, CancellationToken cancellationToken = default)
        {
            var todoItems = await _todoRepository.GetAllAsync(isCompleted, category, search, sortBy, sortDirection, cancellationToken);

            return todoItems.Select(MapToResponse).ToList();
        }

        public async Task<TodoResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var todoItem = await _todoRepository.GetByIdAsync(id, cancellationToken);

            return todoItem is null ? null : MapToResponse(todoItem);
        }

        public async Task<TodoResponse> CreateAsync(CreateTodoRequest request, CancellationToken cancellationToken = default)
        {
            ValidateTitle(request.Title);
            ValidatePriority(request.Priority);
            ValidateDueDate(request.DueDate);

            var todoItem = new TodoItem
            {
                Title = request.Title.Trim(),
                Description = NormalizeText(request.Description),
                Category = NormalizeText(request.Category),
                DueDate = request.DueDate,
                Priority = request.Priority,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                CompletedAt = null
            };

            await _todoRepository.AddAsync(
                todoItem,
                cancellationToken);

            await _todoRepository.SaveChangesAsync(
                cancellationToken);

            return MapToResponse(todoItem);
        }

        public async Task<bool> UpdateAsync(int id, UpdateTodoRequest request, CancellationToken cancellationToken = default)
        {
            ValidateTitle(request.Title);
            ValidatePriority(request.Priority);
            ValidateDueDate(request.DueDate);

            var todoItem = await _todoRepository.GetByIdAsync(id, cancellationToken);

            if (todoItem is null)
            {
                return false;
            }

            todoItem.Title = request.Title.Trim();
            todoItem.Description = NormalizeText(request.Description);
            todoItem.Category = NormalizeText(request.Category);
            todoItem.DueDate = request.DueDate;
            todoItem.Priority = request.Priority;

            await _todoRepository.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> ChangeStatusAsync(int id, ChangeTodoStatusRequest request, CancellationToken cancellationToken = default)
        {
            var todoItem = await _todoRepository.GetByIdAsync(id, cancellationToken);

            if (todoItem is null)
            {
                return false;
            }

            todoItem.IsCompleted = request.IsCompleted;

            todoItem.CompletedAt = request.IsCompleted ? DateTime.UtcNow : null;

            await _todoRepository.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var todoItem = await _todoRepository.GetByIdAsync(id, cancellationToken);

            if (todoItem is null)
            {
                return false;
            }

            _todoRepository.Delete(todoItem);

            await _todoRepository.SaveChangesAsync(cancellationToken);

            return true;
        }

        private static TodoResponse MapToResponse(TodoItem todoItem)
        {
            var statusLabel = todoItem.IsOverdue
                ? "Gecikmiş"
                : todoItem.IsCompleted
                    ? "Tamamlandı"
                    : "Bekliyor";

            return new TodoResponse(
                todoItem.Id,
                todoItem.Title,
                todoItem.Description,
                todoItem.Category,
                todoItem.Priority,
                todoItem.DueDate,
                todoItem.IsCompleted,
                todoItem.IsOverdue,
                statusLabel,
                todoItem.CreatedAt,
                todoItem.CompletedAt);
        }

        private static void ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException(
                    "Başlık boş bırakılamaz.");
            }
        }

        private static void ValidateDueDate(DateTime? dueDate)
        {
            if (!dueDate.HasValue)
            {
                return;
            }

            if (dueDate.Value < DateTime.Now)
            {
                throw new ArgumentException(
                    "Son tarih geçmiş bir tarih ve saat olamaz.");
            }
        }

        private static void ValidatePriority(TodoPriority priority)
        {
            if (!Enum.IsDefined(priority))
            {
                throw new ArgumentException(
                    "Öncelik değeri Low, Medium veya High olmalıdır.");
            }
        }

        private static string? NormalizeText(string? description)
        {
            return string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();
        }
    }
}
