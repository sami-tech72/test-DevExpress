using DevExpress.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DevExpress.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<PortfolioService>();
        services.AddScoped<EmployeeService>();
        return services;
    }
}
