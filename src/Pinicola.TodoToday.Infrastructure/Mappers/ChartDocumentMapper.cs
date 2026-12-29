using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;
using Pinicola.TodoToday.Infrastructure.Documents.V5;

namespace Pinicola.TodoToday.Infrastructure.Mappers;

public static class ChartDocumentMapper
{
    public static ChartDocumentV5 ToDocument(this Chart chart)
    {
        ArgumentNullException.ThrowIfNull(chart);

        return new ChartDocumentV5
        {
            SchemaVersion = ChartDocumentV5.Version,
            Id = chart.Id,
            Name = chart.Name,
            CreatedAt = chart.CreatedAt,
            UpdatedAt = chart.UpdatedAt,
            IsReadOnly = chart.IsReadOnly,
            Quadrants = new QuadrantsDocumentV5
            {
                UrgentImportant = chart.Quadrants.UrgentImportant.ConvertAll(ToDocumentItem),
                ImportantNotUrgent = chart.Quadrants.ImportantNotUrgent.ConvertAll(ToDocumentItem),
                UrgentNotImportant = chart.Quadrants.UrgentNotImportant.ConvertAll(ToDocumentItem),
                NotUrgentNotImportant = chart.Quadrants.NotUrgentNotImportant.ConvertAll(ToDocumentItem),
                Inbox = chart.Quadrants.Inbox.ConvertAll(ToDocumentItem),
            },
        };
    }

    public static Chart ToDomain(this ChartDocumentV5 document)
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

    public static TodoItemDocumentV5 ToDocumentItem(this TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return new TodoItemDocumentV5
        {
            Id = item.Id,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            SortOrder = item.SortOrder,
            Title = item.Title,
            Description = item.Description,
            DueDate = item.DueDate switch
            {
                DueDate due => ToDocumentDueDate(due),
                None => null,
            },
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

    public static TodoItem ToDomainItem(this TodoItemDocumentV5 item)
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
            DueDate = item.DueDate is not null ? ToDomainDueDate(item.DueDate) : None.Value,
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

    private static DueDateDocumentV5 ToDocumentDueDate(DueDate dueDate)
    {
        return new DueDateDocumentV5
        {
            Date = dueDate.Date,
            Recurrence = dueDate.Recurrence switch
            {
                RecurrenceRule rule => ToDocumentRecurrence(rule),
                None => null,
            },
        };
    }

    private static DueDate ToDomainDueDate(DueDateDocumentV5 dueDate)
    {
        return new DueDate
        {
            Date = dueDate.Date,
            Recurrence = dueDate.Recurrence is not null ? ToDomainRecurrence(dueDate.Recurrence) : None.Value,
        };
    }

    private static RecurrenceRuleDocumentV5 ToDocumentRecurrence(RecurrenceRule recurrence)
    {
        return new RecurrenceRuleDocumentV5
        {
            Pattern = recurrence.Pattern switch
            {
                RecurrencePattern.Daily => "daily",
                RecurrencePattern.WorkingDays => "workingDays",
                RecurrencePattern.Weekly => "weekly",
                RecurrencePattern.Monthly => "monthly",
                RecurrencePattern.MonthlyWorkingDayFromStart => "monthlyWorkingDayFromStart",
                RecurrencePattern.MonthlyWorkingDayBeforeEnd => "monthlyWorkingDayBeforeEnd",
                RecurrencePattern.Yearly => "yearly",
                _ => throw new ArgumentOutOfRangeException(nameof(recurrence.Pattern), recurrence.Pattern, null),
            },
            Interval = recurrence.Interval,
            Offset = recurrence.Offset,
        };
    }

    private static RecurrenceRule ToDomainRecurrence(RecurrenceRuleDocumentV5 recurrence)
    {
        return new RecurrenceRule
        {
            Pattern = recurrence.Pattern?.Trim() switch
            {
                "daily" => RecurrencePattern.Daily,
                "workingDays" => RecurrencePattern.WorkingDays,
                "weekly" => RecurrencePattern.Weekly,
                "monthly" => RecurrencePattern.Monthly,
                "monthlyWorkingDayFromStart" => RecurrencePattern.MonthlyWorkingDayFromStart,
                "monthlyWorkingDayBeforeEnd" => RecurrencePattern.MonthlyWorkingDayBeforeEnd,
                "yearly" => RecurrencePattern.Yearly,
                _ => throw new ArgumentOutOfRangeException(nameof(recurrence.Pattern), recurrence.Pattern, $"Unknown recurrence pattern '{recurrence.Pattern}'"),
            },
            Interval = recurrence.Interval,
            Offset = recurrence.Offset,
        };
    }
}
