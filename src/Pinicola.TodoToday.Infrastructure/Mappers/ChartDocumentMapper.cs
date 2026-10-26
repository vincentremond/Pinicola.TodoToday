using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Infrastructure.Documents.V3;

namespace Pinicola.TodoToday.Infrastructure.Mappers;

public static class ChartDocumentMapper
{
    public static ChartDocumentV3 ToDocument(this Chart chart)
    {
        ArgumentNullException.ThrowIfNull(chart);

        return new ChartDocumentV3
        {
            SchemaVersion = ChartDocumentV3.Version,
            Id = chart.Id,
            Name = chart.Name,
            CreatedAt = chart.CreatedAt,
            UpdatedAt = chart.UpdatedAt,
            IsReadOnly = chart.IsReadOnly,
            Quadrants = new QuadrantsDocumentV3
            {
                UrgentImportant = chart.Quadrants.UrgentImportant.ConvertAll(ToDocumentItem),
                ImportantNotUrgent = chart.Quadrants.ImportantNotUrgent.ConvertAll(ToDocumentItem),
                UrgentNotImportant = chart.Quadrants.UrgentNotImportant.ConvertAll(ToDocumentItem),
                NotUrgentNotImportant = chart.Quadrants.NotUrgentNotImportant.ConvertAll(ToDocumentItem),
                Inbox = chart.Quadrants.Inbox.ConvertAll(ToDocumentItem),
            },
        };
    }

    public static Chart ToDomain(this ChartDocumentV3 document)
    {
        ArgumentNullException.ThrowIfNull(document);

        return new Chart
        {
            Id = document.Id,
            Name = document.Name,
            CreatedAt = document.CreatedAt,
            UpdatedAt = document.UpdatedAt,
            IsReadOnly = document.IsReadOnly,
            Quadrants = new Quadrants
            {
                UrgentImportant = document.Quadrants.UrgentImportant.ConvertAll(ToDomainItem),
                ImportantNotUrgent = document.Quadrants.ImportantNotUrgent.ConvertAll(ToDomainItem),
                UrgentNotImportant = document.Quadrants.UrgentNotImportant.ConvertAll(ToDomainItem),
                NotUrgentNotImportant = document.Quadrants.NotUrgentNotImportant.ConvertAll(ToDomainItem),
                Inbox = document.Quadrants.Inbox.ConvertAll(ToDomainItem),
            },
        };
    }

    public static TodoItemDocumentV3 ToDocumentItem(this TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return new TodoItemDocumentV3
        {
            Id = item.Id,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            SortOrder = item.SortOrder,
            Title = item.Title,
            Status = item.Status switch
            {
                TodoItemStatus.Active => "active",
                TodoItemStatus.Done => "done",
                TodoItemStatus.Cancelled => "cancelled",
                TodoItemStatus.Postponed => "postponed",
                _ => throw new ArgumentOutOfRangeException(nameof(item.Status), item.Status, null),
            },
            IsStarted = item.IsStarted,
        };
    }

    public static TodoItem ToDomainItem(this TodoItemDocumentV3 item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return new TodoItem
        {
            Id = item.Id,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            SortOrder = item.SortOrder,
            Title = item.Title,
            Status = item.Status?.Trim().ToLowerInvariant() switch
            {
                "active" => TodoItemStatus.Active,
                "done" => TodoItemStatus.Done,
                "cancelled" => TodoItemStatus.Cancelled,
                "postponed" => TodoItemStatus.Postponed,
                _ => throw new ArgumentOutOfRangeException(nameof(item.Status), item.Status, $"Unknown status '{item.Status}'"),
            },
            IsStarted = item.IsStarted,
        };
    }
}
