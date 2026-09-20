using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.UseCases.Todos;

public union UpdateTodoItemResult(
    UpdateTodoItemResult.ChartNotFound,
    UpdateTodoItemResult.ChartIsReadOnly,
    UpdateTodoItemResult.ItemNotFound,
    UpdateTodoItemResult.Success
)
{
    public sealed record ChartNotFound;

    public sealed record ChartIsReadOnly;

    public sealed record ItemNotFound;

    public sealed record Success(TodoItem Item);
}
