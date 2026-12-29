namespace Pinicola.TodoToday.Infrastructure.Documents.V5;

public record RecurrenceRuleDocumentV5
{
    public required string Pattern { get; init; }
    public required int Interval { get; init; }
    public required int? Offset { get; init; }
}
