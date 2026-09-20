using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.UseCases.Todos;

public union ReorderTodoItemsResult(
    ReorderTodoItemsResult.ChartNotFound,
    ReorderTodoItemsResult.ChartIsReadOnly,
    ReorderTodoItemsResult.InvalidQuadrant,
    ReorderTodoItemsResult.InvalidOrder,
    ReorderTodoItemsResult.Success
)
{
    public sealed record ChartNotFound;

    public sealed record ChartIsReadOnly;

    public sealed record InvalidQuadrant;

    public sealed record InvalidOrder;

    public sealed record Success(Chart Chart);
}
