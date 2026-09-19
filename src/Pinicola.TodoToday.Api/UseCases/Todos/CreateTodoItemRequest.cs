using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.UseCases.Todos;

public record CreateTodoItemRequest
{
    public required string Title { get; init; }
    public required QuadrantType Quadrant { get; init; }
}
