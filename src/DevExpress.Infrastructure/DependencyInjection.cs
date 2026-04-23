using DevExpress.Application.Interfaces;
using DevExpress.Infrastructure.Data;
using DevExpress.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DevExpress.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<InMemoryDataStore>();
        services.AddScoped<ICustomerRepository, InMemoryCustomerRepository>();
        services.AddScoped<IProjectRepository, InMemoryProjectRepository>();
        services.AddScoped<IWorkItemRepository, InMemoryWorkItemRepository>();
        services.AddScoped<IEmployeeRepository, SqlEmployeeRepository>();
        return services;
    }
}
