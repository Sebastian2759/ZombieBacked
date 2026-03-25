using Domain.Helpers;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Adapters;

public static class AdapterServiceRegistration
{
    public static IServiceCollection AddAdapterServices(this IServiceCollection services)
    {
        // AutoMapper con perfil genérico por convención (no requiere perfiles por entidad)
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // Registro automático por convención (interfaces Domain ↔ clases Adapters)
        DependencyInjectionHelper.AddAssemblyServices(
            services,
            Assembly.Load("Domain"),
            Assembly.GetExecutingAssembly());

        return services;
    }
}
