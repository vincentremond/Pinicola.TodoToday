using System.Collections.Immutable;

namespace Pinicola.TodoToday.Infrastructure.Documents.V2;

public record QuadrantsDocumentV2
{
    public required ImmutableList<TodoItemDocumentV2> UrgentImportant { get; init; }
    public required ImmutableList<TodoItemDocumentV2> ImportantNotUrgent { get; init; }
    public required ImmutableList<TodoItemDocumentV2> UrgentNotImportant { get; init; }
    public required ImmutableList<TodoItemDocumentV2> NotUrgentNotImportant { get; init; }
}
