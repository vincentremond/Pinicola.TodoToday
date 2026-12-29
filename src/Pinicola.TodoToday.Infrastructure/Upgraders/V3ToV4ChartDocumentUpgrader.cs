using System.Collections.Immutable;
using Pinicola.TodoToday.Infrastructure.Documents.V3;
using Pinicola.TodoToday.Infrastructure.Documents.V4;

namespace Pinicola.TodoToday.Infrastructure.Upgraders;

public class V3ToV4ChartDocumentUpgrader : IChartDocumentUpgrader<ChartDocumentV3, ChartDocumentV4>
{
    public int FromVersion => ChartDocumentV3.Version;
    public int ToVersion => ChartDocumentV4.Version;

    public ChartDocumentV4 Upgrade(ChartDocumentV3 v3)
    {
        ArgumentNullException.ThrowIfNull(v3);

        var quadrants = v3.Quadrants;
        return new ChartDocumentV4
        {
            SchemaVersion = ChartDocumentV4.Version,
            Id = v3.Id,
            Name = v3.Name,
            CreatedAt = v3.CreatedAt,
            UpdatedAt = v3.UpdatedAt,
            IsReadOnly = v3.IsReadOnly,
            Quadrants = new QuadrantsDocumentV4
            {
                UrgentImportant = quadrants?.UrgentImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV4>.Empty,
                ImportantNotUrgent = quadrants?.ImportantNotUrgent.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV4>.Empty,
                UrgentNotImportant = quadrants?.UrgentNotImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV4>.Empty,
                NotUrgentNotImportant = quadrants?.NotUrgentNotImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV4>.Empty,
                Inbox = quadrants?.Inbox.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV4>.Empty,
            },
        };
    }

    private static TodoItemDocumentV4 UpgradeItem(TodoItemDocumentV3 item)
    {
        return new TodoItemDocumentV4
        {
            Id = item.Id,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            SortOrder = item.SortOrder,
            Title = item.Title,
            Description = string.Empty,
            DueDate = null,
            Status = item.Status,
            IsStarted = item.IsStarted,
        };
    }
}
