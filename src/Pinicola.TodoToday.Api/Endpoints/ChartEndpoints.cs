using Pinicola.TodoToday.Api.Mappers;
using Pinicola.TodoToday.Domain.UseCases.Charts;
using ApiModels = Pinicola.TodoToday.Api.Models;

namespace Pinicola.TodoToday.Api.Endpoints;

public static class ChartEndpoints
{
    public static void MapChartEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/charts");

        group.MapGet("/", ListCharts)
            .Produces<ListChartsResult>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", GetChart)
            .Produces<ApiModels.Chart>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateChart)
            .Produces<ApiModels.Chart>(StatusCodes.Status201Created);

        group.MapPut("/{id:guid}", UpdateChart)
            .Produces<ApiModels.Chart>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", DeleteChart)
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/rollover", RolloverChart)
            .Produces<ApiModels.Chart>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> ListCharts(IListChartsUseCase useCase, CancellationToken ct)
    {
        var result = await useCase.ExecuteAsync(ct);
        return Results.Ok(result);
    }

    private static async Task<IResult> GetChart(Guid id, IGetChartUseCase useCase, CancellationToken ct)
    {
        return await useCase.ExecuteAsync(id, ct) switch
        {
            GetChartResult.Success s => Results.Ok(s.Chart.ToApi()),
            GetChartResult.NotFound => Results.NotFound(),
            null => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> CreateChart(ApiModels.CreateChartRequest request, ICreateChartUseCase useCase, CancellationToken ct)
    {
        var chart = await useCase.ExecuteAsync(request.ToDomain(), ct);
        return Results.Created($"/api/charts/{chart.Id}", chart.ToApi());
    }

    private static async Task<IResult> UpdateChart(Guid id, ApiModels.UpdateChartRequest request, IUpdateChartUseCase useCase, CancellationToken ct)
    {
        var result = await useCase.ExecuteAsync(id, request.ToDomain(), ct);
        return result switch
        {
            UpdateChartResult.Success s => Results.Ok(s.Chart.ToApi()),
            UpdateChartResult.NotFound => Results.NotFound(),
            UpdateChartResult.ChartIsReadOnly => Results.UnprocessableEntity("Chart is read-only"),
            null => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> DeleteChart(Guid id, IDeleteChartUseCase useCase, CancellationToken ct)
    {
        var result = await useCase.ExecuteAsync(id, ct);
        return result switch
        {
            DeleteChartResult.Success => Results.NoContent(),
            DeleteChartResult.NotFound => Results.NotFound(),
            null => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> RolloverChart(Guid id, IRolloverChartUseCase useCase, CancellationToken ct)
    {
        var result = await useCase.ExecuteAsync(id, ct);
        return result switch
        {
            RolloverChartResult.Success s => Results.Ok(s.NewChart.ToApi()),
            RolloverChartResult.NotFound => Results.NotFound(),
            null => Results.InternalServerError(),
        };
    }
}
