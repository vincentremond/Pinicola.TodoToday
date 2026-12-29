using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Extensions;
using Pinicola.LinqValiMapper.Model;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;
using DomainTodoUseCases = Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Mappers;

public class MoveTodoItemRequestValiMapper(
    IValiMapper<ApiModels.QuadrantType, DomainModels.QuadrantType> quadrantMapper
) : IValiMapper<ApiModels.MoveTodoItemRequest, DomainTodoUseCases.MoveTodoItemRequest>
{
    public ValueTask<ValiMapResult<DomainTodoUseCases.MoveTodoItemRequest>> ValiMap(
        ApiModels.MoveTodoItemRequest source,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(source);

        return
            from targetQuadrant in source.TargetQuadrant.IsDefined().ValiMap(quadrantMapper, cancellationToken)
            from targetIndex in source.TargetIndex.NonNegative()
            select new DomainTodoUseCases.MoveTodoItemRequest
            {
                TargetQuadrant = targetQuadrant,
                TargetIndex = targetIndex,
            };
    }
}
