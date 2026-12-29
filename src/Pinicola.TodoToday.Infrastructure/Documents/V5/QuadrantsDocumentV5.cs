using System.Collections.Immutable;

namespace Pinicola.TodoToday.Infrastructure.Documents.V5;

public record QuadrantsDocumentV5
{
    public required ImmutableList<TodoItemDocumentV5> UrgentImportant { get; init; }
    public required ImmutableList<TodoItemDocumentV5> ImportantNotUrgent { get; init; }
    public required ImmutableList<TodoItemDocumentV5> UrgentNotImportant { get; init; }
    public required ImmutableList<TodoItemDocumentV5> NotUrgentNotImportant { get; init; }
    public required ImmutableList<TodoItemDocumentV5> Inbox { get; init; }
}
