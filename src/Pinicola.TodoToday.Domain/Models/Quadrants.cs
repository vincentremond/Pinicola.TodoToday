using System.Collections.Immutable;

namespace Pinicola.TodoToday.Domain.Models;

public record Quadrants
{
    public required ImmutableList<TodoItem> UrgentImportant { get; init; }
    public required ImmutableList<TodoItem> ImportantNotUrgent { get; init; }
    public required ImmutableList<TodoItem> UrgentNotImportant { get; init; }
    public required ImmutableList<TodoItem> NotUrgentNotImportant { get; init; }
    public required ImmutableList<TodoItem> Inbox { get; init; }
}
