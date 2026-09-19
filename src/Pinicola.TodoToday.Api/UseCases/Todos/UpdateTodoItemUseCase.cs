using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.UseCases.Todos;

public interface IUpdateTodoItemUseCase
{
    Task<UpdateTodoItemResult> ExecuteAsync(
        Guid chartId,
        Guid itemId,
        UpdateTodoItemRequest request,
        CancellationToken ct);
}

public class UpdateTodoItemUseCase(IChartStorageService storage) : IUpdateTodoItemUseCase
{
    public async Task<UpdateTodoItemResult> ExecuteAsync(
        Guid chartId,
        Guid itemId,
        UpdateTodoItemRequest request,
        CancellationToken ct)
    {
        var chart = await storage.GetChartAsync(chartId, ct);
        if (chart is null)
        {
            return new UpdateTodoItemResult.ChartNotFound();
        }

        var (item, quadrantKey) = FindItem(chart.Quadrants, itemId);
        if (item is null || quadrantKey is null)
        {
            return new UpdateTodoItemResult.ItemNotFound();
        }

        var now = DateTimeOffset.UtcNow;
        var updatedItem = item with
        {
            Title = request.Title ?? item.Title,
            Status = request.Status ?? item.Status,
            UpdatedAt = now,
        };

        var quadrantList = GetQuadrantList(chart.Quadrants, quadrantKey.Value);
        ImmutableList<TodoItem> newList;
        if (request.Status.HasValue && request.Status.Value == TodoItemStatus.Postponed && item.Status != TodoItemStatus.Postponed)
        {
            newList = quadrantList.Where(i => i.Id != itemId).Concat(new[] { updatedItem }).ToImmutableList();
        }
        else
        {
            newList = quadrantList.Select(i => i.Id == itemId ? updatedItem : i).ToImmutableList();
        }

        var updatedChart = chart with
        {
            Quadrants = SetQuadrant(chart.Quadrants, quadrantKey.Value, newList),
            UpdatedAt = now,
        };

        await storage.SaveChartAsync(updatedChart, ct);
        return new UpdateTodoItemResult.Success(updatedItem);
    }

    private static ImmutableList<TodoItem> GetQuadrantList(Quadrants quadrants, QuadrantType quadrant) =>
        quadrant switch
        {
            QuadrantType.UrgentImportant => quadrants.UrgentImportant,
            QuadrantType.ImportantNotUrgent => quadrants.ImportantNotUrgent,
            QuadrantType.UrgentNotImportant => quadrants.UrgentNotImportant,
            QuadrantType.NotUrgentNotImportant => quadrants.NotUrgentNotImportant,
            _ => throw new ArgumentOutOfRangeException(nameof(quadrant), quadrant, null),
        };

    private static Quadrants SetQuadrant(Quadrants quadrants, QuadrantType quadrant, IEnumerable<TodoItem> items) =>
        quadrant switch
        {
            QuadrantType.UrgentImportant => quadrants with { UrgentImportant = items.ToImmutableList() },
            QuadrantType.ImportantNotUrgent => quadrants with { ImportantNotUrgent = items.ToImmutableList() },
            QuadrantType.UrgentNotImportant => quadrants with { UrgentNotImportant = items.ToImmutableList() },
            QuadrantType.NotUrgentNotImportant => quadrants with { NotUrgentNotImportant = items.ToImmutableList() },
            _ => quadrants,
        };

    private static (TodoItem? item, QuadrantType? quadrantKey) FindItem(Quadrants quadrants, Guid itemId)
    {
        var quadrantKeys = new[]
        {
            (QuadrantType.UrgentImportant, quadrants.UrgentImportant),
            (QuadrantType.ImportantNotUrgent, quadrants.ImportantNotUrgent),
            (QuadrantType.UrgentNotImportant, quadrants.UrgentNotImportant),
            (QuadrantType.NotUrgentNotImportant, quadrants.NotUrgentNotImportant),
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
}
