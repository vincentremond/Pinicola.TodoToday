using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Api.Mappers;

public class RecurrencePatternValiMapper
    : IValiMapper<ApiModels.RecurrencePattern, DomainModels.RecurrencePattern>
{
    public ValueTask<ValiMapResult<DomainModels.RecurrencePattern>> ValiMap(
        ApiModels.RecurrencePattern source,
        CancellationToken cancellationToken
    ) =>
        from pattern in source.IsDefined(expression: "")
        select pattern switch
        {
            ApiModels.RecurrencePattern.Daily => DomainModels.RecurrencePattern.Daily,
            ApiModels.RecurrencePattern.WorkingDays => DomainModels.RecurrencePattern.WorkingDays,
            ApiModels.RecurrencePattern.Weekly => DomainModels.RecurrencePattern.Weekly,
            ApiModels.RecurrencePattern.Monthly => DomainModels.RecurrencePattern.Monthly,
            ApiModels.RecurrencePattern.MonthlyWorkingDayFromStart => DomainModels.RecurrencePattern.MonthlyWorkingDayFromStart,
            ApiModels.RecurrencePattern.MonthlyWorkingDayBeforeEnd => DomainModels.RecurrencePattern.MonthlyWorkingDayBeforeEnd,
            ApiModels.RecurrencePattern.Yearly => DomainModels.RecurrencePattern.Yearly,
            _ => throw new ArgumentOutOfRangeException(nameof(pattern), pattern, null),
        };
}
