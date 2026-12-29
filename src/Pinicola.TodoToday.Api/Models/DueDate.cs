namespace Pinicola.TodoToday.Api.Models;

public record DueDate
{
    public required DateOnly Date { get; init; }
    public required RecurrenceRule? Recurrence { get; init; }
}
