using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;
using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Domain.UseCases.Charts;

public interface IRolloverChartUseCase
{
    Task<RolloverChartResult> ExecuteAsync(Guid chartId, CancellationToken ct);
}

public class RolloverChartUseCase(IChartStorageService storage) : IRolloverChartUseCase
{
    public async Task<RolloverChartResult> ExecuteAsync(Guid chartId, CancellationToken ct)
    {
        var sourceChart = await storage.GetChartAsync(chartId, ct);
        if (sourceChart is null)
        {
            return new RolloverChartResult.NotFound();
        }

        var now = DateTimeOffset.UtcNow;
        var dateString = now.ToString("yyyy-MM-dd");

        ImmutableList<TodoItem> ExtractForNextChart(ImmutableList<TodoItem> list, out ImmutableList<TodoItem> remaining)
        {
            var postponed = list.Where(i => i.Status == TodoItemStatus.Postponed)
                                .Select(i => i with { Status = TodoItemStatus.Active, UpdatedAt = now, IsStarted = false });

            var recurringDone = list
                .Where(i => i.Status == TodoItemStatus.Done)
                .Select(i => i.DueDate switch
                {
                    DueDate { Recurrence: RecurrenceRule rule } due => i with
                    {
                        Id = Guid.NewGuid(),
                        Status = TodoItemStatus.Active,
                        IsStarted = false,
                        DueDate = due with { Date = RecurrenceCalculator.GetNextDueDate(due.Date, rule) },
                        CreatedAt = now,
                        UpdatedAt = now,
                    },
                    DueDate { Recurrence: None } => null,
                    None => null,
                })
                .Where(i => i is not null)
                .Select(i => i!);

            var carried = postponed.Concat(recurringDone)
                                   .Select((item, index) => item with { SortOrder = index })
                                   .ToImmutableList();

            remaining = list.Where(i => i.Status != TodoItemStatus.Postponed).ToImmutableList();
            return carried;
        }

        var newUrgentImportant = ExtractForNextChart(sourceChart.Quadrants.UrgentImportant, out var remUrgentImportant);
        var newImportantNotUrgent = ExtractForNextChart(sourceChart.Quadrants.ImportantNotUrgent, out var remImportantNotUrgent);
        var newUrgentNotImportant = ExtractForNextChart(sourceChart.Quadrants.UrgentNotImportant, out var remUrgentNotImportant);
        var newNotUrgentNotImportant = ExtractForNextChart(sourceChart.Quadrants.NotUrgentNotImportant, out var remNotUrgentNotImportant);
        var newInbox = ExtractForNextChart(sourceChart.Quadrants.Inbox, out var remInbox);

        var updatedSourceChart = sourceChart with
        {
            IsReadOnly = true,
            UpdatedAt = now,
            Quadrants = new Quadrants
            {
                UrgentImportant = remUrgentImportant,
                ImportantNotUrgent = remImportantNotUrgent,
                UrgentNotImportant = remUrgentNotImportant,
                NotUrgentNotImportant = remNotUrgentNotImportant,
                Inbox = remInbox,
            },
        };

        var newChart = new Chart
        {
            Id = Guid.NewGuid(),
            Name = dateString,
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new Quadrants
            {
                UrgentImportant = newUrgentImportant,
                ImportantNotUrgent = newImportantNotUrgent,
                UrgentNotImportant = newUrgentNotImportant,
                NotUrgentNotImportant = newNotUrgentNotImportant,
                Inbox = newInbox,
            },
        };

        await storage.SaveChartAsync(updatedSourceChart, ct);
        await storage.SaveChartAsync(newChart, ct);

        return new RolloverChartResult.Success(newChart);
    }
}
