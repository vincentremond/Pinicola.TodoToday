using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.UseCases.Todos;

public union CreateTodoItemResult(
    CreateTodoItemResult.ChartNotFound,
    CreateTodoItemResult.InvalidQuadrant,
    CreateTodoItemResult.Success
)
{
    public sealed record ChartNotFound;

    public sealed record InvalidQuadrant;

    public sealed record Success(TodoItem Item);
}
