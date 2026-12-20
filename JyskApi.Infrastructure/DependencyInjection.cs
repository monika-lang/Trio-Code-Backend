using System;
using JyskApi.Application.Interfaces;
using JyskApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JyskApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DataContext>(opt=>
            opt.UseSqlServer(configuration.GetConnectionString("MSSqlConnection")));

        services.AddScoped<IAppDbContext>(sp=> sp.GetRequiredService<DataContext>());

        return services;
    }
}
