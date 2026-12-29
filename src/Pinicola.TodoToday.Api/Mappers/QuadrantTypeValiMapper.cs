using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Api.Mappers;

public class QuadrantTypeValiMapper
    : IValiMapper<ApiModels.QuadrantType, DomainModels.QuadrantType>
{
    public ValueTask<ValiMapResult<DomainModels.QuadrantType>> ValiMap(
        ApiModels.QuadrantType source,
        CancellationToken cancellationToken
    ) =>
        from quadrant in source.IsDefined(expression: "")
        select quadrant switch
        {
            ApiModels.QuadrantType.UrgentImportant => DomainModels.QuadrantType.UrgentImportant,
            ApiModels.QuadrantType.ImportantNotUrgent => DomainModels.QuadrantType.ImportantNotUrgent,
            ApiModels.QuadrantType.UrgentNotImportant => DomainModels.QuadrantType.UrgentNotImportant,
            ApiModels.QuadrantType.NotUrgentNotImportant => DomainModels.QuadrantType.NotUrgentNotImportant,
            ApiModels.QuadrantType.Inbox => DomainModels.QuadrantType.Inbox,
            _ => throw new ArgumentOutOfRangeException(nameof(quadrant), quadrant, null),
        };
}
