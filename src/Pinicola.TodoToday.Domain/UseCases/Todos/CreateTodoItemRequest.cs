using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;

namespace Pinicola.TodoToday.Domain.UseCases.Todos;

public record CreateTodoItemRequest
{
    public required string Title { get; init; }
    public string? Description { get; init; }
    public required Option<DueDate> DueDate { get; init; }
    public required QuadrantType Quadrant { get; init; }
}
