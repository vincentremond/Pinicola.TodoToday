using System.Collections.Immutable;

namespace Pinicola.TodoToday.Infrastructure.Documents.V4;

public record QuadrantsDocumentV4
{
    public required ImmutableList<TodoItemDocumentV4> UrgentImportant { get; init; }
    public required ImmutableList<TodoItemDocumentV4> ImportantNotUrgent { get; init; }
    public required ImmutableList<TodoItemDocumentV4> UrgentNotImportant { get; init; }
    public required ImmutableList<TodoItemDocumentV4> NotUrgentNotImportant { get; init; }
    public required ImmutableList<TodoItemDocumentV4> Inbox { get; init; }
}
