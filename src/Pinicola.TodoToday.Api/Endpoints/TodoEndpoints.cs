using Pinicola.TodoToday.Api.Mappers;
using Pinicola.TodoToday.Domain.UseCases.Todos;
using ApiModels = Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.Endpoints;

public static class TodoEndpoints
{
    public static void MapTodoEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/charts/{chartId:guid}/items");

        group.MapPost("/", CreateTodoItem)
            .Produces<ApiModels.TodoItem>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapPut("/{itemId:guid}", UpdateTodoItem)
            .Produces<ApiModels.TodoItem>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{itemId:guid}", DeleteTodoItem)
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPut("/{itemId:guid}/move", MoveTodoItem)
            .Produces<ApiModels.Chart>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest);

        // Bulk reorder — separate route since it doesn't target a single item
        app.MapPut("/api/charts/{chartId:guid}/reorder", ReorderItems)
            .Produces<ApiModels.Chart>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> CreateTodoItem(
        Guid chartId,
        ApiModels.CreateTodoItemRequest request,
        ICreateTodoItemUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await useCase.ExecuteAsync(chartId, request.ToDomain(), ct);
        return result switch
        {
            CreateTodoItemResult.ChartNotFound => Results.NotFound(),
            CreateTodoItemResult.ChartIsReadOnly => Results.UnprocessableEntity("Chart is read-only"),
            CreateTodoItemResult.InvalidQuadrant => Results.BadRequest($"Invalid quadrant: {request.Quadrant}"),
            CreateTodoItemResult.Success s => Results.Created($"/api/charts/{chartId}/items/{s.Item.Id}", s.Item.ToApi()),
            null => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> UpdateTodoItem(
        Guid chartId,
        Guid itemId,
        ApiModels.UpdateTodoItemRequest request,
        IUpdateTodoItemUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await useCase.ExecuteAsync(chartId, itemId, request.ToDomain(), ct);
        return result switch
        {
            UpdateTodoItemResult.Success s => Results.Ok(s.Item.ToApi()),
            UpdateTodoItemResult.ChartNotFound => Results.NotFound(),
            UpdateTodoItemResult.ChartIsReadOnly => Results.UnprocessableEntity("Chart is read-only"),
            UpdateTodoItemResult.ItemNotFound => Results.NotFound(),
            null => Results.InternalServerError(),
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
            DeleteTodoItemResult.ChartIsReadOnly => Results.UnprocessableEntity("Chart is read-only"),
            DeleteTodoItemResult.ItemNotFound => Results.NotFound(),
            null => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> MoveTodoItem(
        Guid chartId,
        Guid itemId,
        ApiModels.MoveTodoItemRequest request,
        IMoveTodoItemUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await useCase.ExecuteAsync(chartId, itemId, request.ToDomain(), ct);
        return result switch
        {
            MoveTodoItemResult.ChartNotFound => Results.NotFound(),
            MoveTodoItemResult.ItemNotFound => Results.NotFound(),
            MoveTodoItemResult.InvalidQuadrant => Results.BadRequest($"Invalid quadrant: {request.TargetQuadrant}"),
            MoveTodoItemResult.Success s => Results.Ok(s.Chart.ToApi()),
            null => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> ReorderItems(
        Guid chartId,
        ApiModels.ReorderTodoItemsRequest request,
        IReorderTodoItemsUseCase useCase,
        CancellationToken ct
    )
    {
        var result = await useCase.ExecuteAsync(chartId, request.ToDomain(), ct);
        return result switch
        {
            ReorderTodoItemsResult.Success s => Results.Ok(s.Chart.ToApi()),
            ReorderTodoItemsResult.ChartNotFound => Results.NotFound(),
            ReorderTodoItemsResult.ChartIsReadOnly => Results.UnprocessableEntity("Chart is read-only"),
            ReorderTodoItemsResult.InvalidQuadrant => Results.BadRequest("Invalid quadrant"),
            ReorderTodoItemsResult.InvalidOrder => Results.BadRequest("Invalid order"),
            null => Results.InternalServerError(),
        };
    }
}
