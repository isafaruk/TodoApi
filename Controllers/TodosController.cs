using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoAPI.DTOs;
using TodoAPI.Entities;
using TodoAPI.Services;

namespace TodoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public sealed class TodosController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodosController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        // GET: api/todos
        // GET: api/todos?isCompleted=true
        // GET: api/todos?isCompleted=false
        [HttpGet]
        public async Task<ActionResult<List<TodoResponse>>> GetAll([FromQuery] bool? isCompleted, [FromQuery] string? category, 
            [FromQuery] string? search, [FromQuery] string? sortBy, 
            [FromQuery] string? sortDirection, CancellationToken cancellationToken)
        {
            var todoItems = await _todoService.GetAllAsync(isCompleted, category, search, 
                sortBy, sortDirection, cancellationToken);

            return Ok(todoItems);
        }

        // GET: api/todos/1
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TodoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TodoResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var todoItem = await _todoService.GetByIdAsync(id, cancellationToken);

            if (todoItem is null)
            {
                return NotFound(new
                {
                    message = "Görev bulunamadı."
                });
            }

            return Ok(todoItem);
        }

        // POST: api/todos
        [HttpPost]
        [ProducesResponseType(typeof(TodoResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TodoResponse>> Create([FromBody] CreateTodoRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var createdTodo = await _todoService.CreateAsync(request, cancellationToken);

                return CreatedAtAction(nameof(GetById), new { id = createdTodo.Id }, createdTodo);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }


        // PUT: api/todos/1
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var updated = await _todoService.UpdateAsync(id, request, cancellationToken);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Güncellenecek görev bulunamadı."
                    });
                }

                return NoContent();
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new
                {
                    message = exception.Message
                });
            }
        }

        // PATCH: api/todos/1/status
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeTodoStatusRequest request, CancellationToken cancellationToken)
        {
            var updated = await _todoService.ChangeStatusAsync(id, request, cancellationToken);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "Görev bulunamadı."
                });
            }

            return NoContent();
        }

        // DELETE: api/todos/1
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await _todoService.DeleteAsync(id, cancellationToken);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Silinecek görev bulunamadı."
                });
            }

            return NoContent();
        }
    }
}
