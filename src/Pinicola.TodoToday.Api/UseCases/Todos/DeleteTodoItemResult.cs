namespace Pinicola.TodoToday.Api.UseCases.Todos;

public union DeleteTodoItemResult(
    DeleteTodoItemResult.ChartNotFound,
    DeleteTodoItemResult.ItemNotFound,
    DeleteTodoItemResult.Success
)
{
    public sealed record ChartNotFound;
    public sealed record ItemNotFound;
    public sealed record Success;
}
