using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Domain.UseCases.Charts;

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
            var itemCount = q.UrgentImportant.Count
                          + q.ImportantNotUrgent.Count
                          + q.UrgentNotImportant.Count
                          + q.NotUrgentNotImportant.Count
                          + q.Inbox.Count
                          ;

            var activeItemCount = q.UrgentImportant.Count(i => i.Status == TodoItemStatus.Active)
                                + q.ImportantNotUrgent.Count(i => i.Status == TodoItemStatus.Active)
                                + q.UrgentNotImportant.Count(i => i.Status == TodoItemStatus.Active)
                                + q.NotUrgentNotImportant.Count(i => i.Status == TodoItemStatus.Active)
                                + q.Inbox.Count(i => i.Status == TodoItemStatus.Active)
                                ;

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
