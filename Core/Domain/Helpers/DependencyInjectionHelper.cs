using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Domain.Helpers;

/// <summary>
/// Registra automáticamente en el contenedor DI todas las clases concretas
/// que implementan interfaces definidas en el ensamblado de Dominio.
/// Convención: una clase por interfaz, registro Transient.
/// </summary>
public static class DependencyInjectionHelper
{
    public static void AddAssemblyServices(
        IServiceCollection services,
        Assembly domainAssembly,
        Assembly concreteAssembly)
    {
        var domainInterfaces = domainAssembly
            .ExportedTypes
            .Where(t => t.IsInterface)
            .ToHashSet();

        var concreteClasses = concreteAssembly
            .ExportedTypes
            .Where(t => t.IsClass && !t.IsAbstract);

        foreach (var @class in concreteClasses)
        {
            foreach (var iface in @class.GetInterfaces())
            {
                if (domainInterfaces.Contains(iface))
                {
                    services.AddTransient(iface, @class);
                }
            }
        }
    }
}
