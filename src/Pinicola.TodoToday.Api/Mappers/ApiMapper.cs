using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainChartUseCases = Pinicola.TodoToday.Domain.UseCases.Charts;
using DomainModels = Pinicola.TodoToday.Domain.Models;
using DomainTodoUseCases = Pinicola.TodoToday.Domain.UseCases.Todos;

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
            DueDate = item.DueDate,
            Status = item.Status.ToApi(),
            IsStarted = item.IsStarted,
        };
    }

    public static ApiModels.TodoItemStatus ToApi(this DomainModels.TodoItemStatus status) => status switch
    {
        DomainModels.TodoItemStatus.Active => ApiModels.TodoItemStatus.Active,
        DomainModels.TodoItemStatus.Done => ApiModels.TodoItemStatus.Done,
        DomainModels.TodoItemStatus.Cancelled => ApiModels.TodoItemStatus.Cancelled,
        DomainModels.TodoItemStatus.Postponed => ApiModels.TodoItemStatus.Postponed,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    public static DomainModels.TodoItemStatus ToDomain(this ApiModels.TodoItemStatus status) => status switch
    {
        ApiModels.TodoItemStatus.Active => DomainModels.TodoItemStatus.Active,
        ApiModels.TodoItemStatus.Done => DomainModels.TodoItemStatus.Done,
        ApiModels.TodoItemStatus.Cancelled => DomainModels.TodoItemStatus.Cancelled,
        ApiModels.TodoItemStatus.Postponed => DomainModels.TodoItemStatus.Postponed,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    public static ApiModels.QuadrantType ToApi(this DomainModels.QuadrantType quadrant) => quadrant switch
    {
        DomainModels.QuadrantType.UrgentImportant => ApiModels.QuadrantType.UrgentImportant,
        DomainModels.QuadrantType.ImportantNotUrgent => ApiModels.QuadrantType.ImportantNotUrgent,
        DomainModels.QuadrantType.UrgentNotImportant => ApiModels.QuadrantType.UrgentNotImportant,
        DomainModels.QuadrantType.NotUrgentNotImportant => ApiModels.QuadrantType.NotUrgentNotImportant,
        DomainModels.QuadrantType.Inbox => ApiModels.QuadrantType.Inbox,
        _ => throw new ArgumentOutOfRangeException(nameof(quadrant), quadrant, null),
    };

    public static DomainModels.QuadrantType ToDomain(this ApiModels.QuadrantType quadrant) => quadrant switch
    {
        ApiModels.QuadrantType.UrgentImportant => DomainModels.QuadrantType.UrgentImportant,
        ApiModels.QuadrantType.ImportantNotUrgent => DomainModels.QuadrantType.ImportantNotUrgent,
        ApiModels.QuadrantType.UrgentNotImportant => DomainModels.QuadrantType.UrgentNotImportant,
        ApiModels.QuadrantType.NotUrgentNotImportant => DomainModels.QuadrantType.NotUrgentNotImportant,
        ApiModels.QuadrantType.Inbox => DomainModels.QuadrantType.Inbox,
        _ => throw new ArgumentOutOfRangeException(nameof(quadrant), quadrant, null),
    };

    public static DomainTodoUseCases.CreateTodoItemRequest ToDomain(this ApiModels.CreateTodoItemRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return new DomainTodoUseCases.CreateTodoItemRequest
        {
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            Quadrant = request.Quadrant.ToDomain(),
        };
    }

    public static DomainTodoUseCases.UpdateTodoItemRequest ToDomain(this ApiModels.UpdateTodoItemRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return new DomainTodoUseCases.UpdateTodoItemRequest
        {
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            ClearDueDate = request.ClearDueDate,
            Status = request.Status.HasValue ? request.Status.Value.ToDomain() : null,
            IsStarted = request.IsStarted,
        };
    }

    public static DomainTodoUseCases.MoveTodoItemRequest ToDomain(this ApiModels.MoveTodoItemRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return new DomainTodoUseCases.MoveTodoItemRequest
        {
            TargetQuadrant = request.TargetQuadrant.ToDomain(),
            TargetIndex = request.TargetIndex,
        };
    }

    public static DomainChartUseCases.CreateChartRequest ToDomain(this ApiModels.CreateChartRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return new DomainChartUseCases.CreateChartRequest
        {
            Name = request.Name,
        };
    }

    public static DomainChartUseCases.UpdateChartRequest ToDomain(this ApiModels.UpdateChartRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return new DomainChartUseCases.UpdateChartRequest
        {
            Name = request.Name,
        };
    }

    public static DomainTodoUseCases.ReorderTodoItemsRequest ToDomain(this ApiModels.ReorderTodoItemsRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return new DomainTodoUseCases.ReorderTodoItemsRequest
        {
            UrgentImportant = request.UrgentImportant,
            ImportantNotUrgent = request.ImportantNotUrgent,
            UrgentNotImportant = request.UrgentNotImportant,
            NotUrgentNotImportant = request.NotUrgentNotImportant,
            Inbox = request.Inbox,
        };
    }
}
