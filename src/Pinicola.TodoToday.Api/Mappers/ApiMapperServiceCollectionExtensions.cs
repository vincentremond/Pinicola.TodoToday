using Pinicola.LinqValiMapper;
using Pinicola.TodoToday.Domain.Models.Monads;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainChartUseCases = Pinicola.TodoToday.Domain.UseCases.Charts;
using DomainModels = Pinicola.TodoToday.Domain.Models;
using DomainTodoUseCases = Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Mappers;

public static class ApiMapperServiceCollectionExtensions
{
    public static IServiceCollection AddApiMappers(this IServiceCollection services)
    {
        services.AddSingleton<IValiMapper<ApiModels.RecurrencePattern, DomainModels.RecurrencePattern>, RecurrencePatternValiMapper>();
        services.AddSingleton<IValiMapper<ApiModels.TodoItemStatus, DomainModels.TodoItemStatus>, TodoItemStatusValiMapper>();
        services.AddSingleton<IValiMapper<ApiModels.QuadrantType, DomainModels.QuadrantType>, QuadrantTypeValiMapper>();
        services.AddSingleton<IValiMapper<ApiModels.RecurrenceRule, DomainModels.RecurrenceRule>, RecurrenceRuleValiMapper>();
        services.AddSingleton<IValiMapper<ApiModels.RecurrenceRule?, Option<DomainModels.RecurrenceRule>>, OptionValiMapper<ApiModels.RecurrenceRule, DomainModels.RecurrenceRule>>();
        services.AddSingleton<IValiMapper<ApiModels.DueDate, DomainModels.DueDate>, DueDateValiMapper>();
        services.AddSingleton<IValiMapper<ApiModels.DueDate?, Option<DomainModels.DueDate>>, OptionValiMapper<ApiModels.DueDate, DomainModels.DueDate>>();
        services.AddSingleton<IValiMapper<ApiModels.CreateChartRequest, DomainChartUseCases.CreateChartRequest>, CreateChartRequestValiMapper>();
        services.AddSingleton<IValiMapper<ApiModels.UpdateChartRequest, DomainChartUseCases.UpdateChartRequest>, UpdateChartRequestValiMapper>();
        services.AddSingleton<IValiMapper<ApiModels.CreateTodoItemRequest, DomainTodoUseCases.CreateTodoItemRequest>, CreateTodoItemRequestValiMapper>();
        services.AddSingleton<IValiMapper<ApiModels.UpdateTodoItemRequest, DomainTodoUseCases.UpdateTodoItemRequest>, UpdateTodoItemRequestValiMapper>();
        services.AddSingleton<IValiMapper<ApiModels.MoveTodoItemRequest, DomainTodoUseCases.MoveTodoItemRequest>, MoveTodoItemRequestValiMapper>();
        services.AddSingleton<IValiMapper<ApiModels.ReorderTodoItemsRequest, DomainTodoUseCases.ReorderTodoItemsRequest>, ReorderTodoItemsRequestValiMapper>();

        return services;
    }
}
