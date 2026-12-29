using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Domain.Models.Monads;

namespace Pinicola.TodoToday.Api.Mappers;

public class OptionValiMapper<TIn, TResult>(
    IValiMapper<TIn, TResult> mapper
) : IValiMapper<TIn?, Option<TResult>>
{
    public ValueTask<ValiMapResult<Option<TResult>>> ValiMap(
        TIn? source,
        CancellationToken cancellationToken
    ) =>
        source is null
            ? ValueTask.FromResult<ValiMapResult<Option<TResult>>>(new Mapped<Option<TResult>>(None.Value, string.Empty))
            : from mapped in mapper.ValiMap(source, cancellationToken)
              select (Option<TResult>)mapped;
}
