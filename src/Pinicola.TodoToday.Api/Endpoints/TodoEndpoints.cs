using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Endpoints;

public static class TodoEndpoints
{
    public static void MapTodoEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/charts/{chartId:guid}/items");

        group.MapPost("/", CreateTodoItem);
        group.MapPut("/{itemId:guid}", UpdateTodoItem);
        group.MapDelete("/{itemId:guid}", DeleteTodoItem);
        group.MapPut("/{itemId:guid}/move", MoveTodoItem);

        // Bulk reorder — separate route since it doesn't target a single item
        app.MapPut("/api/charts/{chartId:guid}/reorder", ReorderItems);
    }

    private static async Task<IResult> CreateTodoItem(
        Guid chartId,
        CreateTodoItemRequest request,
        CreateTodoItemUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await useCase.ExecuteAsync(chartId, request, ct);
        return result switch
        {
            CreateTodoItemUseCase.Result.ChartNotFound => Results.NotFound(),
            CreateTodoItemUseCase.Result.InvalidQuadrant => Results.BadRequest($"Invalid quadrant: {request.Quadrant}"),
            CreateTodoItemUseCase.Result.Success s => Results.Created($"/api/charts/{chartId}/items/{s.Item.Id}", s.Item),
            null => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> UpdateTodoItem(
        Guid chartId,
        Guid itemId,
        UpdateTodoItemRequest request,
        UpdateTodoItemUseCase useCase,
        CancellationToken ct
    )
    {
        var updatedItem = await useCase.ExecuteAsync(chartId, itemId, request, ct);
        return updatedItem is null ? Results.NotFound() : Results.Ok(updatedItem);
    }

    private static async Task<IResult> DeleteTodoItem(
        Guid chartId,
        Guid itemId,
        DeleteTodoItemUseCase useCase,
        CancellationToken ct
    )
    {
        var deleted = await useCase.ExecuteAsync(chartId, itemId, ct);
        return deleted ? Results.NoContent() : Results.NotFound();
    }

    private static async Task<IResult> MoveTodoItem(
        Guid chartId,
        Guid itemId,
        MoveTodoItemRequest request,
        MoveTodoItemUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await useCase.ExecuteAsync(chartId, itemId, request, ct);
        return result switch
        {
            MoveTodoItemUseCase.Result.ChartNotFound => Results.NotFound(),
            MoveTodoItemUseCase.Result.ItemNotFound => Results.NotFound(),
            MoveTodoItemUseCase.Result.InvalidQuadrant => Results.BadRequest($"Invalid quadrant: {request.TargetQuadrant}"),
            MoveTodoItemUseCase.Result.Success s => Results.Ok(s.Chart),
            _ => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> ReorderItems(
        Guid chartId,
        ReorderRequest request,
        ReorderTodoItemsUseCase useCase,
        CancellationToken ct
    )
    {
        var updatedChart = await useCase.ExecuteAsync(chartId, request, ct);
        return updatedChart is null ? Results.NotFound() : Results.Ok(updatedChart);
    }
}
