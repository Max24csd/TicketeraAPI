using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketeraAPI.Application.Interfaces;
using TicketeraAPI.Infrastructure.Persistence;
using TicketeraAPI.Infrastructure.Repositories;

namespace TicketeraAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(
                configuration.GetConnectionString(
                    "DefaultConnection"),
                ServerVersion.AutoDetect(
                    configuration.GetConnectionString(
                        "DefaultConnection"))));

        services.AddScoped<
            IUsuarioRepository,
            UsuarioRepository>();

        return services;
    }
}