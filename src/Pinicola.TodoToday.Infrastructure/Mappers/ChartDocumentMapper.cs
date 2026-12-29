using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Infrastructure.Documents.V4;

namespace Pinicola.TodoToday.Infrastructure.Mappers;

public static class ChartDocumentMapper
{
    public static ChartDocumentV4 ToDocument(this Chart chart)
    {
        ArgumentNullException.ThrowIfNull(chart);

        return new ChartDocumentV4
        {
            SchemaVersion = ChartDocumentV4.Version,
            Id = chart.Id,
            Name = chart.Name,
            CreatedAt = chart.CreatedAt,
            UpdatedAt = chart.UpdatedAt,
            IsReadOnly = chart.IsReadOnly,
            Quadrants = new QuadrantsDocumentV4
            {
                UrgentImportant = chart.Quadrants.UrgentImportant.ConvertAll(ToDocumentItem),
                ImportantNotUrgent = chart.Quadrants.ImportantNotUrgent.ConvertAll(ToDocumentItem),
                UrgentNotImportant = chart.Quadrants.UrgentNotImportant.ConvertAll(ToDocumentItem),
                NotUrgentNotImportant = chart.Quadrants.NotUrgentNotImportant.ConvertAll(ToDocumentItem),
                Inbox = chart.Quadrants.Inbox.ConvertAll(ToDocumentItem),
            },
        };
    }

    public static Chart ToDomain(this ChartDocumentV4 document)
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

    public static TodoItemDocumentV4 ToDocumentItem(this TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return new TodoItemDocumentV4
        {
            Id = item.Id,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            SortOrder = item.SortOrder,
            Title = item.Title,
            Description = item.Description,
            DueDate = item.DueDate,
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

    public static TodoItem ToDomainItem(this TodoItemDocumentV4 item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return new TodoItem
        {
            Id = item.Id,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            SortOrder = item.SortOrder,
            Title = item.Title,
            Description = item.Description,
            DueDate = item.DueDate,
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
