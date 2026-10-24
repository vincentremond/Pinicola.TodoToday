using Microsoft.Extensions.DependencyInjection;
using Pinicola.TodoToday.Domain.UseCases.Charts;
using Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Domain.UseCases;

public static class UseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        // Chart Use Cases
        services.AddSingleton<IListChartsUseCase, ListChartsUseCase>();
        services.AddSingleton<IGetChartUseCase, GetChartUseCase>();
        services.AddSingleton<ICreateChartUseCase, CreateChartUseCase>();
        services.AddSingleton<IUpdateChartUseCase, UpdateChartUseCase>();
        services.AddSingleton<IDeleteChartUseCase, DeleteChartUseCase>();
        services.AddSingleton<IRolloverChartUseCase, RolloverChartUseCase>();

        // Todo Use Cases
        services.AddSingleton<ICreateTodoItemUseCase, CreateTodoItemUseCase>();
        services.AddSingleton<IUpdateTodoItemUseCase, UpdateTodoItemUseCase>();
        services.AddSingleton<IDeleteTodoItemUseCase, DeleteTodoItemUseCase>();
        services.AddSingleton<IMoveTodoItemUseCase, MoveTodoItemUseCase>();
        services.AddSingleton<IReorderTodoItemsUseCase, ReorderTodoItemsUseCase>();

        return services;
    }
}
