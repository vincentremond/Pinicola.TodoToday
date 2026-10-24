using System.Collections.Immutable;
using Pinicola.TodoToday.Infrastructure.Documents.V1;
using Pinicola.TodoToday.Infrastructure.Documents.V2;

namespace Pinicola.TodoToday.Infrastructure.Upgraders;

public class V1ToV2ChartDocumentUpgrader : IChartDocumentUpgrader<ChartDocumentV1, ChartDocumentV2>
{
    public int FromVersion => ChartDocumentV1.Version;
    public int ToVersion => ChartDocumentV2.Version;

    public ChartDocumentV2 Upgrade(ChartDocumentV1 v1)
    {
        ArgumentNullException.ThrowIfNull(v1);

        var quadrants = v1.Quadrants;
        return new ChartDocumentV2
        {
            SchemaVersion = ChartDocumentV2.Version,
            Id = v1.Id,
            Name = v1.Name ?? string.Empty,
            CreatedAt = v1.CreatedAt,
            UpdatedAt = v1.UpdatedAt,
            IsReadOnly = v1.IsReadOnly,
            Quadrants = new QuadrantsDocumentV2
            {
                UrgentImportant = quadrants?.UrgentImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV2>.Empty,
                ImportantNotUrgent = quadrants?.ImportantNotUrgent.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV2>.Empty,
                UrgentNotImportant = quadrants?.UrgentNotImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV2>.Empty,
                NotUrgentNotImportant = quadrants?.NotUrgentNotImportant.ConvertAll(UpgradeItem) ?? ImmutableList<TodoItemDocumentV2>.Empty,
            },
        };
    }

    private static TodoItemDocumentV2 UpgradeItem(TodoItemDocumentV1 item)
    {
        return new TodoItemDocumentV2
        {
            Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            SortOrder = item.SortOrder,
            Title = item.Title ?? string.Empty,
            Status = NormalizeStatus(item.Status),
            IsStarted = item.IsStarted,
        };
    }

    private static string NormalizeStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return "active";
        }

        return status.Trim().ToLowerInvariant();
    }
}
