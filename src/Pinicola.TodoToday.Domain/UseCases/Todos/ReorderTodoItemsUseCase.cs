using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Domain.UseCases.Todos;

public interface IReorderTodoItemsUseCase
{
    Task<ReorderTodoItemsResult> ExecuteAsync(
        Guid chartId,
        ReorderTodoItemsRequest request,
        CancellationToken ct);
}

public class ReorderTodoItemsUseCase(IChartStorageService storage) : IReorderTodoItemsUseCase
{
    public async Task<ReorderTodoItemsResult> ExecuteAsync(
        Guid chartId,
        ReorderTodoItemsRequest request,
        CancellationToken ct)
    {
        var chart = await storage.GetChartAsync(chartId, ct);
        if (chart is null)
        {
            return new ReorderTodoItemsResult.ChartNotFound();
        }

        if (chart.IsReadOnly)
        {
            return new ReorderTodoItemsResult.ChartIsReadOnly();
        }

        // Collect all items into a dictionary for fast lookup
        var allItems = GetAllItems(chart.Quadrants).ToDictionary(i => i.Id);

        var updatedChart = chart with
        {
            Quadrants = new Quadrants
            {
                UrgentImportant = RebuildQuadrant(request.UrgentImportant, allItems),
                ImportantNotUrgent = RebuildQuadrant(request.ImportantNotUrgent, allItems),
                UrgentNotImportant = RebuildQuadrant(request.UrgentNotImportant, allItems),
                NotUrgentNotImportant = RebuildQuadrant(request.NotUrgentNotImportant, allItems),
                Inbox = RebuildQuadrant(request.Inbox, allItems),
            },
            UpdatedAt = DateTimeOffset.UtcNow,
        };

        await storage.SaveChartAsync(updatedChart, ct);
        return new ReorderTodoItemsResult.Success(updatedChart);
    }

    private static IEnumerable<TodoItem> GetAllItems(Quadrants quadrants) =>
        quadrants.UrgentImportant
            .Concat(quadrants.ImportantNotUrgent)
            .Concat(quadrants.UrgentNotImportant)
            .Concat(quadrants.NotUrgentNotImportant)
            .Concat(quadrants.Inbox);

    private static ImmutableList<TodoItem> RebuildQuadrant(IEnumerable<Guid> orderedIds, Dictionary<Guid, TodoItem> lookup) =>
        orderedIds
            .Where(lookup.ContainsKey)
            .Select((id, i) => lookup[id] with { SortOrder = i })
            .ToImmutableList();
}
