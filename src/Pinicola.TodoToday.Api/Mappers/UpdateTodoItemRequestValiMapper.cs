using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;
using DomainTodoUseCases = Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Mappers;

public class UpdateTodoItemRequestValiMapper(
    IValiMapper<ApiModels.DueDate, DomainModels.DueDate> dueDateMapper,
    IValiMapper<ApiModels.TodoItemStatus, DomainModels.TodoItemStatus> statusMapper
) : IValiMapper<ApiModels.UpdateTodoItemRequest, DomainTodoUseCases.UpdateTodoItemRequest>
{
    public ValueTask<ValiMapResult<DomainTodoUseCases.UpdateTodoItemRequest>> ValiMap(
        ApiModels.UpdateTodoItemRequest source,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(source);

        return
            from title in source.Title.MayBeNull(t => t.NotWhiteSpace())
            from description in source.Description.MayBeNull()
            from dueDate in source.DueDate.MayBeNull(dueDateMapper, cancellationToken)
            from clearDueDate in source.ClearDueDate.MayBeNull()
            from status in source.Status.MayBeNull(statusMapper, cancellationToken)
            from isStarted in source.IsStarted.MayBeNull()
            select new DomainTodoUseCases.UpdateTodoItemRequest
            {
                Title = title,
                Description = description,
                DueDate = dueDate,
                ClearDueDate = clearDueDate,
                Status = status,
                IsStarted = isStarted,
            };
    }
}
