using Pinicola.TodoToday.Domain.Models.Monads;

namespace Pinicola.TodoToday.Domain.Models;

public record DueDate
{
    public required DateOnly Date { get; init; }
    public required Option<RecurrenceRule> Recurrence { get; init; }
}
