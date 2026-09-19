using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.UseCases.Todos;

public record MoveTodoItemRequest
{
    public required QuadrantType TargetQuadrant { get; init; }
    public required int TargetIndex { get; init; }
}
