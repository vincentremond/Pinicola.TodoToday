using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainChartUseCases = Pinicola.TodoToday.Domain.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Mappers;

public class UpdateChartRequestValiMapper
    : IValiMapper<ApiModels.UpdateChartRequest, DomainChartUseCases.UpdateChartRequest>
{
    public ValueTask<ValiMapResult<DomainChartUseCases.UpdateChartRequest>> ValiMap(
        ApiModels.UpdateChartRequest source,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(source);

        return
            from name in source.Name.NotWhiteSpace()
            select new DomainChartUseCases.UpdateChartRequest
            {
                Name = name,
            };
    }
}
