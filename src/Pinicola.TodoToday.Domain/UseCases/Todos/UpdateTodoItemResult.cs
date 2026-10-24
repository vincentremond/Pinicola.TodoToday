using Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Domain.UseCases.Todos;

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
