namespace Pinicola.TodoToday.Api.Models;

public record MoveTodoItemRequest
{
    public required QuadrantType TargetQuadrant { get; init; }
    public required int TargetIndex { get; init; }
}
