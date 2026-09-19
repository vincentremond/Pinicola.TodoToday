using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Endpoints;

public static class ChartEndpoints
{
    public static void MapChartEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/charts");

        group.MapGet("/", ListCharts);
        group.MapGet("/{id:guid}", GetChart);
        group.MapPost("/", CreateChart);
        group.MapPut("/{id:guid}", UpdateChart);
        group.MapDelete("/{id:guid}", DeleteChart);
    }

    private static async Task<IResult> ListCharts(IListChartsUseCase useCase, CancellationToken ct)
    {
        var charts = await useCase.ExecuteAsync(ct);
        return Results.Ok(charts);
    }

    private static async Task<IResult> GetChart(Guid id, IGetChartUseCase useCase, CancellationToken ct)
    {
        return await useCase.ExecuteAsync(id, ct) switch
        {
            GetChartResult.Success s => Results.Ok(s.Chart),
            GetChartResult.NotFound => Results.NotFound(),
            null => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> CreateChart(CreateChartRequest request, ICreateChartUseCase useCase, CancellationToken ct)
    {
        var chart = await useCase.ExecuteAsync(request, ct);
        return Results.Created($"/api/charts/{chart.Id}", chart);
    }

    private static async Task<IResult> UpdateChart(Guid id, UpdateChartRequest request, IUpdateChartUseCase useCase, CancellationToken ct)
    {
        var result = await useCase.ExecuteAsync(id, request, ct);
        return result switch
        {
            UpdateChartResult.Success s => Results.Ok(s.Chart),
            UpdateChartResult.NotFound => Results.NotFound(),
            _ => Results.InternalServerError(),
        };
    }

    private static async Task<IResult> DeleteChart(Guid id, IDeleteChartUseCase useCase, CancellationToken ct)
    {
        var result = await useCase.ExecuteAsync(id, ct);
        return result switch
        {
            DeleteChartResult.Success => Results.NoContent(),
            DeleteChartResult.NotFound => Results.NotFound(),
            _ => Results.InternalServerError(),
        };
    }
}
