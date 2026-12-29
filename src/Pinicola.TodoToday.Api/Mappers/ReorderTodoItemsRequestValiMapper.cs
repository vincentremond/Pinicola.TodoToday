using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainTodoUseCases = Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Mappers;

public class ReorderTodoItemsRequestValiMapper
    : IValiMapper<ApiModels.ReorderTodoItemsRequest, DomainTodoUseCases.ReorderTodoItemsRequest>
{
    public ValueTask<ValiMapResult<DomainTodoUseCases.ReorderTodoItemsRequest>> ValiMap(
        ApiModels.ReorderTodoItemsRequest source,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(source);

        return
            from urgentImportant in source.UrgentImportant.ValiMapEach(id => id.NotEmpty())
            from importantNotUrgent in source.ImportantNotUrgent.ValiMapEach(id => id.NotEmpty())
            from urgentNotImportant in source.UrgentNotImportant.ValiMapEach(id => id.NotEmpty())
            from notUrgentNotImportant in source.NotUrgentNotImportant.ValiMapEach(id => id.NotEmpty())
            from inbox in source.Inbox.ValiMapEach(id => id.NotEmpty())
            select new DomainTodoUseCases.ReorderTodoItemsRequest
            {
                UrgentImportant = urgentImportant,
                ImportantNotUrgent = importantNotUrgent,
                UrgentNotImportant = urgentNotImportant,
                NotUrgentNotImportant = notUrgentNotImportant,
                Inbox = inbox,
            };
    }
}
