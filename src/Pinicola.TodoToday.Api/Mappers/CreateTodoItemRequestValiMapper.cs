using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Domain.Models.Monads;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;
using DomainTodoUseCases = Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Mappers;

public class CreateTodoItemRequestValiMapper(
    IValiMapper<ApiModels.DueDate?, Option<DomainModels.DueDate>> dueDateMapper,
    IValiMapper<ApiModels.QuadrantType, DomainModels.QuadrantType> quadrantMapper
) : IValiMapper<ApiModels.CreateTodoItemRequest, DomainTodoUseCases.CreateTodoItemRequest>
{
    public ValueTask<ValiMapResult<DomainTodoUseCases.CreateTodoItemRequest>> ValiMap(
        ApiModels.CreateTodoItemRequest source,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(source);

        return
            from title in source.Title.NotWhiteSpace()
            from description in source.Description.MayBeNull()
            from dueDate in source.DueDate.MayBeNull().ValiMap(dueDateMapper, cancellationToken)
            from quadrant in source.Quadrant.IsDefined().ValiMap(quadrantMapper, cancellationToken)
            select new DomainTodoUseCases.CreateTodoItemRequest
            {
                Title = title,
                Description = description,
                DueDate = dueDate,
                Quadrant = quadrant,
            };
    }
}
