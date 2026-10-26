using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Domain.UseCases.Charts;

public interface ICreateChartUseCase
{
    Task<Chart> ExecuteAsync(CreateChartRequest request, CancellationToken ct);
}

public class CreateChartUseCase(IChartStorageService storage) : ICreateChartUseCase
{
    public async Task<Chart> ExecuteAsync(CreateChartRequest request, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var chart = new Chart
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new Quadrants
            {
                UrgentImportant = ImmutableList<TodoItem>.Empty,
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
                Inbox = ImmutableList<TodoItem>.Empty,
            },
        };

        await storage.SaveChartAsync(chart, ct);
        return chart;
    }
}
