using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Arbresoft.Homebox.Client.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMediator(this IServiceCollection services)
    {
        services.AddMediatR(config => 
            config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        
        return services;
    }
}