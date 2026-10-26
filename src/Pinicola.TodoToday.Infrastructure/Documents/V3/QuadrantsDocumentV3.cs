using System.Collections.Immutable;

namespace Pinicola.TodoToday.Infrastructure.Documents.V3;

public record QuadrantsDocumentV3
{
    public required ImmutableList<TodoItemDocumentV3> UrgentImportant { get; init; }
    public required ImmutableList<TodoItemDocumentV3> ImportantNotUrgent { get; init; }
    public required ImmutableList<TodoItemDocumentV3> UrgentNotImportant { get; init; }
    public required ImmutableList<TodoItemDocumentV3> NotUrgentNotImportant { get; init; }
    public required ImmutableList<TodoItemDocumentV3> Inbox { get; init; }
}
