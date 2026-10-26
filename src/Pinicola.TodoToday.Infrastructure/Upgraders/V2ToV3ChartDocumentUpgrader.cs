using System.Collections.Immutable;
using Pinicola.TodoToday.Infrastructure.Documents.V2;
using Pinicola.TodoToday.Infrastructure.Documents.V3;

namespace Pinicola.TodoToday.Infrastructure.Upgraders;

public class V2ToV3ChartDocumentUpgrader : IChartDocumentUpgrader<ChartDocumentV2, ChartDocumentV3>
{
    public int FromVersion => ChartDocumentV2.Version;
    public int ToVersion => ChartDocumentV3.Version;

    public ChartDocumentV3 Upgrade(ChartDocumentV2 v2)
    {
        ArgumentNullException.ThrowIfNull(v2);

        var quadrants = v2.Quadrants;
        return new ChartDocumentV3
        {
            SchemaVersion = ChartDocumentV3.Version,
            Id = v2.Id,
            Name = v2.Name,
            CreatedAt = v2.CreatedAt,
            UpdatedAt = v2.UpdatedAt,
            IsReadOnly = v2.IsReadOnly,
            Quadrants = new QuadrantsDocumentV3
            {
                UrgentImportant = quadrants?.UrgentImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV3>.Empty,
                ImportantNotUrgent = quadrants?.ImportantNotUrgent.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV3>.Empty,
                UrgentNotImportant = quadrants?.UrgentNotImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV3>.Empty,
                NotUrgentNotImportant = quadrants?.NotUrgentNotImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV3>.Empty,
                Inbox = ImmutableList<TodoItemDocumentV3>.Empty,
            },
        };
    }

    private static TodoItemDocumentV3 UpgradeItem(TodoItemDocumentV2 item)
    {
        return new TodoItemDocumentV3
        {
            Id = item.Id,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            SortOrder = item.SortOrder,
            Title = item.Title,
            Status = item.Status,
            IsStarted = item.IsStarted,
        };
    }
}
