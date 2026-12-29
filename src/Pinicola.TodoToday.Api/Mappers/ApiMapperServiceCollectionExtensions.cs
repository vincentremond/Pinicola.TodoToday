using Pinicola.LinqValiMapper.DependencyInjection;

namespace Pinicola.TodoToday.Api.Mappers;

public static class ApiMapperServiceCollectionExtensions
{
    public static IServiceCollection AddApiMappers(this IServiceCollection services) =>
        services
            .AddValiMappersFromAssemblyContaining<CreateChartRequestValiMapper>(ServiceLifetime.Singleton)
            .AddValiMapperWrapper(typeof(OptionValiMapper<,>), ServiceLifetime.Singleton);
}
