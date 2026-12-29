using Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Domain.UseCases.Todos;

public record CreateTodoItemRequest
{
    public required string Title { get; init; }
    public string? Description { get; init; }
    public DateOnly? DueDate { get; init; }
    public required QuadrantType Quadrant { get; init; }
}
