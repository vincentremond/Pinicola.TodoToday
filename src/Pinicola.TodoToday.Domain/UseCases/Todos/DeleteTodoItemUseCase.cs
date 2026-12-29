using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Domain.UseCases.Todos;

public interface IDeleteTodoItemUseCase
{
    Task<DeleteTodoItemResult> ExecuteAsync(
        Guid chartId,
        Guid itemId,
        CancellationToken ct);
}

public class DeleteTodoItemUseCase(IChartStorageService storage) : IDeleteTodoItemUseCase
{
    public async Task<DeleteTodoItemResult> ExecuteAsync(
        Guid chartId,
        Guid itemId,
        CancellationToken ct)
    {
        var chart = await storage.GetChartAsync(chartId, ct);
        if (chart is null)
        {
            return new DeleteTodoItemResult.ChartNotFound();
        }

        if (chart.IsReadOnly)
        {
            return new DeleteTodoItemResult.ChartIsReadOnly();
        }

        var (item, quadrantKey) = FindItem(chart.Quadrants, itemId);
        if (item is null || quadrantKey is null)
        {
            return new DeleteTodoItemResult.ItemNotFound();
        }

        var quadrantList = GetQuadrantList(chart.Quadrants, quadrantKey.Value);
        var newList = ReindexSortOrders(quadrantList.Where(i => i.Id != itemId));
        var updatedChart = chart with
        {
            Quadrants = SetQuadrant(chart.Quadrants, quadrantKey.Value, newList),
            UpdatedAt = DateTimeOffset.UtcNow,
        };

        await storage.SaveChartAsync(updatedChart, ct);
        return new DeleteTodoItemResult.Success();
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
