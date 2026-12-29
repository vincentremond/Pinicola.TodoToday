using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Domain.UseCases.Todos;

public interface ICreateTodoItemUseCase
{
    Task<CreateTodoItemResult> ExecuteAsync(
        Guid chartId,
        CreateTodoItemRequest request,
        CancellationToken ct
    );
}

public class CreateTodoItemUseCase(IChartStorageService storage) : ICreateTodoItemUseCase
{
    public async Task<CreateTodoItemResult> ExecuteAsync(
        Guid chartId,
        CreateTodoItemRequest request,
        CancellationToken ct
    )
    {
        var chart = await storage.GetChartAsync(chartId, ct);
        if (chart is null)
        {
            return new CreateTodoItemResult.ChartNotFound();
        }

        if (chart.IsReadOnly)
        {
            return new CreateTodoItemResult.ChartIsReadOnly();
        }

        if (!Enum.IsDefined(request.Quadrant))
        {
            return new CreateTodoItemResult.InvalidQuadrant();
        }

        var quadrantList = GetQuadrantList(chart.Quadrants, request.Quadrant);
        var now = DateTimeOffset.UtcNow;
        var item = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description ?? string.Empty,
            DueDate = request.DueDate,
            Status = TodoItemStatus.Active,
            SortOrder = quadrantList.Count,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = false,
        };

        var updatedQuadrants = SetQuadrant(chart.Quadrants, request.Quadrant, quadrantList.Add(item));
        var updatedChart = chart with
        {
            Quadrants = updatedQuadrants,
            UpdatedAt = now,
        };

        await storage.SaveChartAsync(updatedChart, ct);
        return new CreateTodoItemResult.Success(item);
    }

    private static ImmutableList<TodoItem> GetQuadrantList(Quadrants quadrants, QuadrantType quadrant) =>
        quadrant switch
        {
            QuadrantType.UrgentImportant => quadrants.UrgentImportant,
            QuadrantType.ImportantNotUrgent => quadrants.ImportantNotUrgent,
            QuadrantType.UrgentNotImportant => quadrants.UrgentNotImportant,
            QuadrantType.NotUrgentNotImportant => quadrants.NotUrgentNotImportant,
            QuadrantType.Inbox => quadrants.Inbox,
            _ => throw new ArgumentOutOfRangeException(nameof(quadrant), quadrant, null),
        };

    private static Quadrants SetQuadrant(Quadrants quadrants, QuadrantType quadrant, IEnumerable<TodoItem> items) =>
        quadrant switch
        {
            QuadrantType.UrgentImportant => quadrants with { UrgentImportant = items.ToImmutableList() },
            QuadrantType.ImportantNotUrgent => quadrants with { ImportantNotUrgent = items.ToImmutableList() },
            QuadrantType.UrgentNotImportant => quadrants with { UrgentNotImportant = items.ToImmutableList() },
            QuadrantType.NotUrgentNotImportant => quadrants with { NotUrgentNotImportant = items.ToImmutableList() },
            QuadrantType.Inbox => quadrants with { Inbox = items.ToImmutableList() },
            _ => throw new ArgumentOutOfRangeException(nameof(quadrant), quadrant, null),
        };
}
