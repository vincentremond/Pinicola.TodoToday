using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;

namespace Pinicola.TodoToday.Api.UseCases.Todos;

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
            Status = TodoItemStatus.Active,
            SortOrder = quadrantList.Count,
            CreatedAt = now,
            UpdatedAt = now,
        };

        int firstNonActiveIndex = quadrantList.FindIndex(i => i.Status != TodoItemStatus.Active);
        var updatedList = firstNonActiveIndex < 0
            ? quadrantList.Add(item)
            : quadrantList.Insert(firstNonActiveIndex, item);

        var updatedQuadrants = SetQuadrant(chart.Quadrants, request.Quadrant, updatedList);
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
}
