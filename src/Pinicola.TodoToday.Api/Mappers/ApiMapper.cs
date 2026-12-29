using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;
using DomainMonads = Pinicola.TodoToday.Domain.Models.Monads;

namespace Pinicola.TodoToday.Api.Mappers;

public static class ApiMapper
{
    public static ApiModels.Chart ToApi(this DomainModels.Chart chart)
    {
        ArgumentNullException.ThrowIfNull(chart);

        return new ApiModels.Chart
        {
            Id = chart.Id,
            Name = chart.Name,
            CreatedAt = chart.CreatedAt,
            UpdatedAt = chart.UpdatedAt,
            IsReadOnly = chart.IsReadOnly,
            Quadrants = chart.Quadrants.ToApi(),
        };
    }

    public static ApiModels.Quadrants ToApi(this DomainModels.Quadrants quadrants)
    {
        ArgumentNullException.ThrowIfNull(quadrants);

        return new ApiModels.Quadrants
        {
            UrgentImportant = quadrants.UrgentImportant.ConvertAll(ToApi),
            ImportantNotUrgent = quadrants.ImportantNotUrgent.ConvertAll(ToApi),
            UrgentNotImportant = quadrants.UrgentNotImportant.ConvertAll(ToApi),
            NotUrgentNotImportant = quadrants.NotUrgentNotImportant.ConvertAll(ToApi),
            Inbox = quadrants.Inbox.ConvertAll(ToApi),
        };
    }

    public static ApiModels.TodoItem ToApi(this DomainModels.TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return new ApiModels.TodoItem
        {
            Id = item.Id,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            SortOrder = item.SortOrder,
            Title = item.Title,
            Description = item.Description,
            DueDate = item.DueDate switch
            {
                DomainModels.DueDate due => due.ToApi(),
                DomainMonads.None => null,
            },
            Status = item.Status.ToApi(),
            IsStarted = item.IsStarted,
        };
    }

    public static ApiModels.DueDate ToApi(this DomainModels.DueDate dueDate)
    {
        ArgumentNullException.ThrowIfNull(dueDate);

        return new ApiModels.DueDate
        {
            Date = dueDate.Date,
            Recurrence = dueDate.Recurrence switch
            {
                DomainModels.RecurrenceRule rule => rule.ToApi(),
                DomainMonads.None => null,
            },
        };
    }

    public static ApiModels.RecurrenceRule ToApi(this DomainModels.RecurrenceRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);

        return new ApiModels.RecurrenceRule
        {
            Pattern = rule.Pattern.ToApi(),
            Interval = rule.Interval,
            Offset = rule.Offset,
        };
    }

    public static ApiModels.RecurrencePattern ToApi(this DomainModels.RecurrencePattern pattern) => pattern switch
    {
        DomainModels.RecurrencePattern.Daily => ApiModels.RecurrencePattern.Daily,
        DomainModels.RecurrencePattern.WorkingDays => ApiModels.RecurrencePattern.WorkingDays,
        DomainModels.RecurrencePattern.Weekly => ApiModels.RecurrencePattern.Weekly,
        DomainModels.RecurrencePattern.Monthly => ApiModels.RecurrencePattern.Monthly,
        DomainModels.RecurrencePattern.MonthlyWorkingDayFromStart => ApiModels.RecurrencePattern.MonthlyWorkingDayFromStart,
        DomainModels.RecurrencePattern.MonthlyWorkingDayBeforeEnd => ApiModels.RecurrencePattern.MonthlyWorkingDayBeforeEnd,
        DomainModels.RecurrencePattern.Yearly => ApiModels.RecurrencePattern.Yearly,
        _ => throw new ArgumentOutOfRangeException(nameof(pattern), pattern, null),
    };

    public static ApiModels.TodoItemStatus ToApi(this DomainModels.TodoItemStatus status) => status switch
    {
        DomainModels.TodoItemStatus.Active => ApiModels.TodoItemStatus.Active,
        DomainModels.TodoItemStatus.Done => ApiModels.TodoItemStatus.Done,
        DomainModels.TodoItemStatus.Cancelled => ApiModels.TodoItemStatus.Cancelled,
        DomainModels.TodoItemStatus.Postponed => ApiModels.TodoItemStatus.Postponed,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };
}
