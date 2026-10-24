using Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Domain.UseCases.Todos;

public record MoveTodoItemRequest
{
    public required QuadrantType TargetQuadrant { get; init; }
    public required int TargetIndex { get; init; }
}
