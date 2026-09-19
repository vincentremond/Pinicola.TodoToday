using Pinicola.TodoToday.Api.UseCases.Charts;
using Pinicola.TodoToday.Api.UseCases.Todos;

namespace Pinicola.TodoToday.Api.UseCases;

public static class UseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        // Chart Use Cases
        services.AddScoped<ListChartsUseCase>();
        services.AddScoped<GetChartUseCase>();
        services.AddScoped<CreateChartUseCase>();
        services.AddScoped<UpdateChartUseCase>();
        services.AddScoped<DeleteChartUseCase>();

        // Todo Use Cases
        services.AddScoped<CreateTodoItemUseCase>();
        services.AddScoped<UpdateTodoItemUseCase>();
        services.AddScoped<DeleteTodoItemUseCase>();
        services.AddScoped<MoveTodoItemUseCase>();
        services.AddScoped<ReorderTodoItemsUseCase>();

        return services;
    }
}
