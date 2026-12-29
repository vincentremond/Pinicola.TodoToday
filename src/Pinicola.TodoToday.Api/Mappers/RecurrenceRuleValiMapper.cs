using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Api.Mappers;

public class RecurrenceRuleValiMapper(
    IValiMapper<ApiModels.RecurrencePattern, DomainModels.RecurrencePattern> patternMapper
) : IValiMapper<ApiModels.RecurrenceRule, DomainModels.RecurrenceRule>
{
    public ValueTask<ValiMapResult<DomainModels.RecurrenceRule>> ValiMap(
        ApiModels.RecurrenceRule source,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(source);

        return
            from pattern in source.Pattern.IsDefined().ValiMap(patternMapper, cancellationToken)
            from interval in source.Interval.Positive()
            from offset in source.Offset.MayBeNull(o => o.Positive())
            select new DomainModels.RecurrenceRule
            {
                Pattern = pattern,
                Interval = interval,
                Offset = offset,
            };
    }
}
