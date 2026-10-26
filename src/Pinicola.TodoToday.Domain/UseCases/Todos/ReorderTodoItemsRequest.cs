using System.Collections.Immutable;

namespace Pinicola.TodoToday.Domain.UseCases.Todos;

public record ReorderTodoItemsRequest
{
    public required ImmutableList<Guid> UrgentImportant { get; init; }
    public required ImmutableList<Guid> ImportantNotUrgent { get; init; }
    public required ImmutableList<Guid> UrgentNotImportant { get; init; }
    public required ImmutableList<Guid> NotUrgentNotImportant { get; init; }
    public required ImmutableList<Guid> Inbox { get; init; }
}
