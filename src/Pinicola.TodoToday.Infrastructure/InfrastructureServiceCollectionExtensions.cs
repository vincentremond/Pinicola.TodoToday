using Microsoft.Extensions.DependencyInjection;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Infrastructure.Services;
using Pinicola.TodoToday.Infrastructure.Upgraders;

namespace Pinicola.TodoToday.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<V1ToV2ChartDocumentUpgrader>();
        services.AddSingleton<V2ToV3ChartDocumentUpgrader>();
        services.AddSingleton<V3ToV4ChartDocumentUpgrader>();
        services.AddSingleton<V4ToV5ChartDocumentUpgrader>();
        services.AddSingleton<IChartDocumentMigrationPipeline, ChartDocumentMigrationPipeline>();
        services.AddSingleton<IChartStorageService, ChartStorageService>();
        return services;
    }
}
