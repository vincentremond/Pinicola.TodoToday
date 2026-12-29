using Pinicola.TodoToday.Domain.Models.Monads;

namespace Pinicola.TodoToday.Domain.Models;

public record TodoItem
{
    public required Guid Id { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset? UpdatedAt { get; init; }
    public required int SortOrder { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required Option<DueDate> DueDate { get; init; }
    public required TodoItemStatus Status { get; init; }
    public required bool IsStarted { get; init; }
}
