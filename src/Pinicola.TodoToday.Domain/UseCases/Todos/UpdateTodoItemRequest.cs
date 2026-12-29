using Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Domain.UseCases.Todos;

public record UpdateTodoItemRequest
{
    public string? Title { get; init; }
    public string? Description { get; init; }
    public DateOnly? DueDate { get; init; }
    public bool? ClearDueDate { get; init; }
    public TodoItemStatus? Status { get; init; }
    public bool? IsStarted { get; init; }
}
