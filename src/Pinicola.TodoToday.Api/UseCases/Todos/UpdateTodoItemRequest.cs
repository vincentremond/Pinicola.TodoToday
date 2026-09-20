using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.UseCases.Todos;

public record UpdateTodoItemRequest
{
    public string? Title { get; init; }
    public TodoItemStatus? Status { get; init; }
    public bool? IsStarted { get; init; }
}
