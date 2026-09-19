using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.UseCases.Todos;

public union MoveTodoItemResult(
    MoveTodoItemResult.ChartNotFound,
    MoveTodoItemResult.InvalidQuadrant,
    MoveTodoItemResult.ItemNotFound,
    MoveTodoItemResult.Success
)
{
    public record ChartNotFound;

    public record InvalidQuadrant;

    public record ItemNotFound;

    public record Success(Chart Chart);
}
