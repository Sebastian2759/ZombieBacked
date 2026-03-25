using Domain.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Context;
using System.Reflection;

namespace Persistence;

public static class PersistenceServiceRegistration
{
    public static IServiceCollection AddPersistenceServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("AppDbContext"),
                sql => sql.EnableRetryOnFailure(maxRetryCount: 3)));

        // Registro automático por convención (interfaces Domain ↔ clases Persistence)
        DependencyInjectionHelper.AddAssemblyServices(
            services,
            Assembly.Load("Domain"),
            Assembly.GetExecutingAssembly());

        return services;
    }
}
