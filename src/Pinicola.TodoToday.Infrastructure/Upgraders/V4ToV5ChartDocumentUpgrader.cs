using System.Collections.Immutable;
using Pinicola.TodoToday.Infrastructure.Documents.V4;
using Pinicola.TodoToday.Infrastructure.Documents.V5;

namespace Pinicola.TodoToday.Infrastructure.Upgraders;

public class V4ToV5ChartDocumentUpgrader : IChartDocumentUpgrader<ChartDocumentV4, ChartDocumentV5>
{
    public int FromVersion => ChartDocumentV4.Version;
    public int ToVersion => ChartDocumentV5.Version;

    public ChartDocumentV5 Upgrade(ChartDocumentV4 v4)
    {
        ArgumentNullException.ThrowIfNull(v4);

        var quadrants = v4.Quadrants;
        return new ChartDocumentV5
        {
            SchemaVersion = ChartDocumentV5.Version,
            Id = v4.Id,
            Name = v4.Name,
            CreatedAt = v4.CreatedAt,
            UpdatedAt = v4.UpdatedAt,
            IsReadOnly = v4.IsReadOnly,
            Quadrants = new QuadrantsDocumentV5
            {
                UrgentImportant = quadrants?.UrgentImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV5>.Empty,
                ImportantNotUrgent = quadrants?.ImportantNotUrgent.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV5>.Empty,
                UrgentNotImportant = quadrants?.UrgentNotImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV5>.Empty,
                NotUrgentNotImportant = quadrants?.NotUrgentNotImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV5>.Empty,
                Inbox = quadrants?.Inbox.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV5>.Empty,
            },
        };
    }

    private static TodoItemDocumentV5 UpgradeItem(TodoItemDocumentV4 item)
    {
        return new TodoItemDocumentV5
        {
            Id = item.Id,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            SortOrder = item.SortOrder,
            Title = item.Title,
            Description = item.Description,
            DueDate = item.DueDate.HasValue
                ? new DueDateDocumentV5 { Date = item.DueDate.Value, Recurrence = null }
                : null,
            Status = item.Status,
            IsStarted = item.IsStarted,
        };
    }
}
