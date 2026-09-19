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

    private static async Task<IResult> ListCharts(ListChartsUseCase useCase, CancellationToken ct)
    {
        var charts = await useCase.ExecuteAsync(ct);
        return Results.Ok(charts);
    }

    private static async Task<IResult> GetChart(Guid id, GetChartUseCase useCase, CancellationToken ct)
    {
        var chart = await useCase.ExecuteAsync(id, ct);
        return chart is null ? Results.NotFound() : Results.Ok(chart);
    }

    private static async Task<IResult> CreateChart(CreateChartRequest request, CreateChartUseCase useCase, CancellationToken ct)
    {
        var chart = await useCase.ExecuteAsync(request, ct);
        return Results.Created($"/api/charts/{chart.Id}", chart);
    }

    private static async Task<IResult> UpdateChart(Guid id, UpdateChartRequest request, UpdateChartUseCase useCase, CancellationToken ct)
    {
        var updated = await useCase.ExecuteAsync(id, request, ct);
        return updated is null ? Results.NotFound() : Results.Ok(updated);
    }

    private static async Task<IResult> DeleteChart(Guid id, DeleteChartUseCase useCase, CancellationToken ct)
    {
        var deleted = await useCase.ExecuteAsync(id, ct);
        return deleted ? Results.NoContent() : Results.NotFound();
    }
}

