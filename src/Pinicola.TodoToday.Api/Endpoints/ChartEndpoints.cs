using Microsoft.AspNetCore.Http.HttpResults;
using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.AspNetCore;
using Pinicola.TodoToday.Api.Mappers;
using Pinicola.TodoToday.Domain.UseCases.Charts;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainChartUseCases = Pinicola.TodoToday.Domain.UseCases.Charts;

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
        => Results.Ok(await useCase.ExecuteAsync(ct));

    private static async Task<IResult> GetChart(Guid id, IGetChartUseCase useCase, CancellationToken ct)
        => await useCase.ExecuteAsync(id, ct) switch
        {
            GetChartResult.Success s => Results.Ok(s.Chart.ToApi()),
            GetChartResult.NotFound => Results.NotFound(),
        };

    private static ValueTask<Results<IResult, ValidationProblem>> CreateChart(
        ApiModels.CreateChartRequest request,
        IValiMapper<ApiModels.CreateChartRequest, DomainChartUseCases.CreateChartRequest> mapper,
        ICreateChartUseCase useCase,
        CancellationToken ct
    ) => mapper.ValiMap(request, ct).ToResult(async domainRequest =>
        {
            var chart = await useCase.ExecuteAsync(domainRequest, ct);
            return Results.Created($"/api/charts/{chart.Id}", chart.ToApi());
        }
    );

    private static ValueTask<Results<IResult, ValidationProblem>> UpdateChart(
        Guid id,
        ApiModels.UpdateChartRequest request,
        IValiMapper<ApiModels.UpdateChartRequest, DomainChartUseCases.UpdateChartRequest> mapper,
        IUpdateChartUseCase useCase,
        CancellationToken ct
    ) => mapper.ValiMap(request, ct).ToResult(async domainRequest => await useCase.ExecuteAsync(id, domainRequest, ct) switch
        {
            UpdateChartResult.Success s => Results.Ok(s.Chart.ToApi()),
            UpdateChartResult.NotFound => Results.NotFound(),
            UpdateChartResult.ChartIsReadOnly => Results.UnprocessableEntity("Chart is read-only"),
        }
    );

    private static async Task<IResult> DeleteChart(Guid id, IDeleteChartUseCase useCase, CancellationToken ct)
        => await useCase.ExecuteAsync(id, ct) switch
        {
            DeleteChartResult.Success => Results.NoContent(),
            DeleteChartResult.NotFound => Results.NotFound(),
        };

    private static async Task<IResult> RolloverChart(Guid id, IRolloverChartUseCase useCase, CancellationToken ct)
        => await useCase.ExecuteAsync(id, ct) switch
        {
            RolloverChartResult.Success s => Results.Ok(s.NewChart.ToApi()),
            RolloverChartResult.NotFound => Results.NotFound(),
        };
}
