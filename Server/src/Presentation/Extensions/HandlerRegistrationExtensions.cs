using System.Reflection;
using Server.Application.Interfaces;

namespace Server.Presentation.Extensions;

public static class HandlerRegistrationExtensions
{
    public static IServiceCollection AddRequestHandlers(this IServiceCollection services)
    {
        var handlerType = typeof(IRequestHandler<,>);
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        
        foreach (var assembly in assemblies)
        {
            try
            {
                var handlers = assembly.GetTypes()
                    .Where(t => !t.IsAbstract && t.GetInterfaces().Any(i => 
                        i.IsGenericType && i.GetGenericTypeDefinition() == handlerType))
                    .ToList();

                foreach (var handler in handlers)
                {
                    var interfaces = handler.GetInterfaces()
                        .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerType)
                        .ToList();

                    foreach (var @interface in interfaces)
                    {
                        services.AddScoped(@interface, handler);
                    }
                }
            }
            catch
            {
                // Skip assemblies that can't be scanned
            }
        }

        return services;
    }
}
