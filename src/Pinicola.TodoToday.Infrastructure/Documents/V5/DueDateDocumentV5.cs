namespace Pinicola.TodoToday.Infrastructure.Documents.V5;

public record DueDateDocumentV5
{
    public required DateOnly Date { get; init; }
    public required RecurrenceRuleDocumentV5? Recurrence { get; init; }
}
