namespace Pinicola.TodoToday.Api.Models;

public record UpdateTodoItemRequest
{
    public string? Title { get; init; }
    public TodoItemStatus? Status { get; init; }
    public bool? IsStarted { get; init; }
}
