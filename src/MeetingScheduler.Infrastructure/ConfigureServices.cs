using Microsoft.Extensions.DependencyInjection;
using MeetingScheduler.Infrastructure.Persistence;

namespace MeetingScheduler.Infrastructure;

public static class ConfigureServices
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddSingleton<IDataContext, DataContext>();

        return services;
    }
}