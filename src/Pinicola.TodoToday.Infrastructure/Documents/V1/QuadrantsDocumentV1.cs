using System.Collections.Immutable;

namespace Pinicola.TodoToday.Infrastructure.Documents.V1;

public record QuadrantsDocumentV1
{
    public ImmutableList<TodoItemDocumentV1> UrgentImportant { get; init; } = [];
    public ImmutableList<TodoItemDocumentV1> ImportantNotUrgent { get; init; } = [];
    public ImmutableList<TodoItemDocumentV1> UrgentNotImportant { get; init; } = [];
    public ImmutableList<TodoItemDocumentV1> NotUrgentNotImportant { get; init; } = [];
}
