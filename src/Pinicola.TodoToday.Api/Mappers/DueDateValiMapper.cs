using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Domain.Models.Monads;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Api.Mappers;

public class DueDateValiMapper(
    IValiMapper<ApiModels.RecurrenceRule?, Option<DomainModels.RecurrenceRule>> recurrenceRuleMapper
) : IValiMapper<ApiModels.DueDate, DomainModels.DueDate>
{
    public ValueTask<ValiMapResult<DomainModels.DueDate>> ValiMap(
        ApiModels.DueDate source,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(source);

        return
            from date in source.Date.NotEqual(default)
            from recurrence in source.Recurrence.MayBeNull().ValiMap(recurrenceRuleMapper, cancellationToken)
            select new DomainModels.DueDate
            {
                Date = date,
                Recurrence = recurrence,
            };
    }
}
