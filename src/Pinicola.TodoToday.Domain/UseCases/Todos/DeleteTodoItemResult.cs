namespace Pinicola.TodoToday.Domain.UseCases.Todos;

public union DeleteTodoItemResult(
    DeleteTodoItemResult.ChartNotFound,
    DeleteTodoItemResult.ChartIsReadOnly,
    DeleteTodoItemResult.ItemNotFound,
    DeleteTodoItemResult.Success
)
{
    public sealed record ChartNotFound;
    public sealed record ChartIsReadOnly;
    public sealed record ItemNotFound;
    public sealed record Success;
}
