using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainChartUseCases = Pinicola.TodoToday.Domain.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Mappers;

public class CreateChartRequestValiMapper
    : IValiMapper<ApiModels.CreateChartRequest, DomainChartUseCases.CreateChartRequest>
{
    public ValueTask<ValiMapResult<DomainChartUseCases.CreateChartRequest>> ValiMap(
        ApiModels.CreateChartRequest source,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(source);

        return
            from name in source.Name.NotWhiteSpace()
            select new DomainChartUseCases.CreateChartRequest
            {
                Name = name,
            };
    }
}
