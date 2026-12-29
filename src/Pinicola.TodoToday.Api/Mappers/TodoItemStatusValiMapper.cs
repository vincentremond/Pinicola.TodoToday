using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Api.Mappers;

public class TodoItemStatusValiMapper
    : IValiMapper<ApiModels.TodoItemStatus, DomainModels.TodoItemStatus>
{
    public ValueTask<ValiMapResult<DomainModels.TodoItemStatus>> ValiMap(
        ApiModels.TodoItemStatus source,
        CancellationToken cancellationToken
    ) =>
        from status in source.IsDefined(expression: "")
        select status switch
        {
            ApiModels.TodoItemStatus.Active => DomainModels.TodoItemStatus.Active,
            ApiModels.TodoItemStatus.Done => DomainModels.TodoItemStatus.Done,
            ApiModels.TodoItemStatus.Cancelled => DomainModels.TodoItemStatus.Cancelled,
            ApiModels.TodoItemStatus.Postponed => DomainModels.TodoItemStatus.Postponed,
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
        };
}
