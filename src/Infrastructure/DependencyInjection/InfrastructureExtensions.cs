using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using utmmarket.Infrastructure.Data;
using utmmarket.Infrastructure.Repositories;
using utmmarket.Core.Repositories;

namespace utmmarket.Infrastructure.DependencyInjection;

/// <summary>
/// Bloque de extensión de C# 14 para el registro de servicios de infraestructura.
/// </summary>
public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Configuración de Opciones con Validación al Inicio
        services.AddOptions<DatabaseOptions>()
            .BindConfiguration(DatabaseOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Registro de la Factoría de Conexiones
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        
        // Registro de Repositorios
        services.AddScoped<IProductRepository, ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, SaleRepositoryImpl>();
        services.AddScoped<ICustomerRepository, CustomerRepositoryImpl>();
        
        return services;
    }
}
