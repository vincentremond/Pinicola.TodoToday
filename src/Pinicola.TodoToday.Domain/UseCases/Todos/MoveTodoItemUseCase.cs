using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Domain.UseCases.Todos;

public interface IMoveTodoItemUseCase
{
    Task<MoveTodoItemResult> ExecuteAsync(
        Guid chartId,
        Guid itemId,
        MoveTodoItemRequest request,
        CancellationToken ct
    );
}

public class MoveTodoItemUseCase(IChartStorageService storage) : IMoveTodoItemUseCase
{
    public async Task<MoveTodoItemResult> ExecuteAsync(
        Guid chartId,
        Guid itemId,
        MoveTodoItemRequest request,
        CancellationToken ct
    )
    {
        var chart = await storage.GetChartAsync(chartId, ct);
        if (chart is null)
        {
            return new MoveTodoItemResult.ChartNotFound();
        }

        if (!Enum.IsDefined(request.TargetQuadrant))
        {
            return new MoveTodoItemResult.InvalidQuadrant();
        }

        var (item, sourceKey) = FindItem(chart.Quadrants, itemId);
        if (item is null || sourceKey is null)
        {
            return new MoveTodoItemResult.ItemNotFound();
        }

        var targetList = GetQuadrantList(chart.Quadrants, request.TargetQuadrant);

        var now = DateTimeOffset.UtcNow;
        var updatedItem = item with { UpdatedAt = now };

        // Build new source list (without the item)
        var sourceList = GetQuadrantList(chart.Quadrants, sourceKey.Value);
        var newSourceList = ReindexSortOrders(sourceList.Where(i => i.Id != itemId));

        // Build new target list (with the item inserted)
        var targetWithoutItem = targetList.Where(i => i.Id != itemId).ToList();
        var insertIndex = Math.Clamp(request.TargetIndex, 0, targetWithoutItem.Count);
        targetWithoutItem.Insert(insertIndex, updatedItem);
        var newTargetList = ReindexSortOrders(targetWithoutItem);

        // Rebuild quadrants
        var updatedQuadrants = SetQuadrant(chart.Quadrants, sourceKey.Value, newSourceList);
        updatedQuadrants = SetQuadrant(updatedQuadrants, request.TargetQuadrant, newTargetList);

        var updatedChart = chart with
        {
            Quadrants = updatedQuadrants,
            UpdatedAt = now,
        };
        await storage.SaveChartAsync(updatedChart, ct);

        return new MoveTodoItemResult.Success(updatedChart);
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

    private static (TodoItem? item, QuadrantType? quadrantKey) FindItem(Quadrants quadrants, Guid itemId)
    {
        var quadrantKeys = new[]
        {
            (QuadrantType.UrgentImportant, quadrants.UrgentImportant),
            (QuadrantType.ImportantNotUrgent, quadrants.ImportantNotUrgent),
            (QuadrantType.UrgentNotImportant, quadrants.UrgentNotImportant),
            (QuadrantType.NotUrgentNotImportant, quadrants.NotUrgentNotImportant),
            (QuadrantType.Inbox, quadrants.Inbox),
        };

        foreach (var (key, list) in quadrantKeys)
        {
            var item = list.FirstOrDefault(i => i.Id == itemId);
            if (item is not null)
            {
                return (item, key);
            }
        }

        return (null, null);
    }

    private static ImmutableList<TodoItem> ReindexSortOrders(IEnumerable<TodoItem> items) =>
        items.Select((item, i) => item with { SortOrder = i }).ToImmutableList();
}
