using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.UseCases.Todos;

public union ReorderTodoItemsResult(
    ReorderTodoItemsResult.ChartNotFound,
    ReorderTodoItemsResult.Success
)
{
    public sealed record ChartNotFound;
    public sealed record Success(Chart Chart);
}
