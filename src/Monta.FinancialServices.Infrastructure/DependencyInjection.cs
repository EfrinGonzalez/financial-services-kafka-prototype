using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Monta.FinancialServices.Application.Abstractions;
using Monta.FinancialServices.Infrastructure.Persistence;

namespace Monta.FinancialServices.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Sqlite") ?? "Data Source=monta-financial-services.db";
        services.AddDbContext<FinancialServicesDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<FinancialServicesDbContext>());
        return services;
    }
}
