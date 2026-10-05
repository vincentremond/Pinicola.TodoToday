using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.UseCases.Charts;

public record ListChartsResult(ImmutableList<ListChartsResult.ChartSummary> Charts)
{
    /// <summary>
    /// Lightweight summary returned when listing charts (without all items).
    /// </summary>
    public record ChartSummary
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required DateTimeOffset CreatedAt { get; init; }
        public required DateTimeOffset? UpdatedAt { get; init; }
        public required bool IsReadOnly { get; init; }
        public required int ItemCount { get; init; }
        public required int ActiveItemCount { get; init; }

        public static ChartSummary FromChart(Chart chart)
        {
            var q = chart.Quadrants;
            var itemCount = (q?.UrgentImportant?.Count ?? 0)
                          + (q?.ImportantNotUrgent?.Count ?? 0)
                          + (q?.UrgentNotImportant?.Count ?? 0)
                          + (q?.NotUrgentNotImportant?.Count ?? 0);
                          
            var activeItemCount = (q?.UrgentImportant?.Count(i => i.Status == TodoItemStatus.Active) ?? 0)
                                + (q?.ImportantNotUrgent?.Count(i => i.Status == TodoItemStatus.Active) ?? 0)
                                + (q?.UrgentNotImportant?.Count(i => i.Status == TodoItemStatus.Active) ?? 0)
                                + (q?.NotUrgentNotImportant?.Count(i => i.Status == TodoItemStatus.Active) ?? 0);

            return new ChartSummary
            {
                Id = chart.Id,
                Name = chart.Name,
                CreatedAt = chart.CreatedAt,
                UpdatedAt = chart.UpdatedAt,
                IsReadOnly = chart.IsReadOnly,
                ItemCount = itemCount,
                ActiveItemCount = activeItemCount,
            };
        }
    }

    public static ListChartsResult FromChartSummaries(ImmutableList<ChartSummary> summaries)
        => new(summaries);
}
