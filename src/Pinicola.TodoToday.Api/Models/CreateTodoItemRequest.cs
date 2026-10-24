namespace Pinicola.TodoToday.Api.Models;

public record CreateTodoItemRequest
{
    public required string Title { get; init; }
    public required QuadrantType Quadrant { get; init; }
}
