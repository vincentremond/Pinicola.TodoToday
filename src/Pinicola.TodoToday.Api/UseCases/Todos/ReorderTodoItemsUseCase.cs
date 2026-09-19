using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.UseCases.Todos;

public class ReorderTodoItemsUseCase(IChartStorageService storage)
{
    public async Task<Chart?> ExecuteAsync(
        Guid chartId,
        ReorderRequest request,
        CancellationToken ct)
    {
        var chart = await storage.GetChartAsync(chartId, ct);
        if (chart is null)
        {
            return null;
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
            },
            UpdatedAt = DateTimeOffset.UtcNow,
        };

        await storage.SaveChartAsync(updatedChart, ct);
        return updatedChart;
    }

    private static IEnumerable<TodoItem> GetAllItems(Quadrants quadrants) =>
        quadrants.UrgentImportant
            .Concat(quadrants.ImportantNotUrgent)
            .Concat(quadrants.UrgentNotImportant)
            .Concat(quadrants.NotUrgentNotImportant);

    private static ImmutableList<TodoItem> RebuildQuadrant(IEnumerable<Guid> orderedIds, Dictionary<Guid, TodoItem> lookup) =>
        orderedIds
            .Where(lookup.ContainsKey)
            .Select((id, i) => lookup[id] with { SortOrder = i })
            .ToImmutableList();
}
