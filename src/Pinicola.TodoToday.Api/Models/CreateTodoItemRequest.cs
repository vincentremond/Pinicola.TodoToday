namespace Pinicola.TodoToday.Api.Models;

public record CreateTodoItemRequest
{
    public required string Title { get; init; }
    public string? Description { get; init; }
    public DueDate? DueDate { get; init; }
    public required QuadrantType Quadrant { get; init; }
}
