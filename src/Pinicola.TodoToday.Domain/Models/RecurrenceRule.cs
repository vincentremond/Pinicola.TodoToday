namespace Pinicola.TodoToday.Domain.Models;

public record RecurrenceRule
{
    public required RecurrencePattern Pattern { get; init; }
    public required int Interval { get; init; }
    public required int? Offset { get; init; }
}
