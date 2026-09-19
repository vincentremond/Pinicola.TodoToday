using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Endpoints;

public static class TodoEndpoints
{
    public static void MapTodoEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/charts/{chartId:guid}/items");

        group.MapPost("/", CreateTodoItem)
            .Produces<TodoItem>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapPut("/{itemId:guid}", UpdateTodoItem)
            .Produces<TodoItem>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{itemId:guid}", DeleteTodoItem)
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPut("/{itemId:guid}/move", MoveTodoItem)
            .Produces<Chart>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest);

        // Bulk reorder — separate route since it doesn't target a single item
        app.MapPut("/api/charts/{chartId:guid}/reorder", ReorderItems)
            .Produces<Chart>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> CreateTodoItem(
        Guid chartId,
        CreateTodoItemRequest request,
        ICreateTodoItemUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await useCase.ExecuteAsync(chartId, request, ct);
        return result switch
        {
            CreateTodoItemResult.ChartNotFound => Results.NotFound(),
            CreateTodoItemResult.InvalidQuadrant => Results.BadRequest($"Invalid quadrant: {request.Quadrant}"),
            CreateTodoItemResult.Success s => Results.Created($"/api/charts/{chartId}/items/{s.Item.Id}", s.Item),
            null => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> UpdateTodoItem(
        Guid chartId,
        Guid itemId,
        UpdateTodoItemRequest request,
        IUpdateTodoItemUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await useCase.ExecuteAsync(chartId, itemId, request, ct);
        return result switch
        {
            UpdateTodoItemResult.Success s => Results.Ok(s.Item),
            UpdateTodoItemResult.ChartNotFound => Results.NotFound(),
            UpdateTodoItemResult.ItemNotFound => Results.NotFound(),
            _ => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> DeleteTodoItem(
        Guid chartId,
        Guid itemId,
        IDeleteTodoItemUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await useCase.ExecuteAsync(chartId, itemId, ct);
        return result switch
        {
            DeleteTodoItemResult.Success => Results.NoContent(),
            DeleteTodoItemResult.ChartNotFound => Results.NotFound(),
            DeleteTodoItemResult.ItemNotFound => Results.NotFound(),
            _ => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> MoveTodoItem(
        Guid chartId,
        Guid itemId,
        MoveTodoItemRequest request,
        IMoveTodoItemUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await useCase.ExecuteAsync(chartId, itemId, request, ct);
        return result switch
        {
            MoveTodoItemResult.ChartNotFound => Results.NotFound(),
            MoveTodoItemResult.ItemNotFound => Results.NotFound(),
            MoveTodoItemResult.InvalidQuadrant => Results.BadRequest($"Invalid quadrant: {request.TargetQuadrant}"),
            MoveTodoItemResult.Success s => Results.Ok(s.Chart),
            _ => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> ReorderItems(
        Guid chartId,
        ReorderTodoItemsRequest request,
        IReorderTodoItemsUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await useCase.ExecuteAsync(chartId, request, ct);
        return result switch
        {
            ReorderTodoItemsResult.Success s => Results.Ok(s.Chart),
            ReorderTodoItemsResult.ChartNotFound => Results.NotFound(),
            _ => Results.InternalServerError(),
        };
    }
}
