using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // Still needed for IConfiguration when we had it
using Microsoft.Extensions.DependencyInjection;
using ProjectTracker.Domain.Interfaces;
using ProjectTracker.Domain.Validators;
using ProjectTracker.Infrastructure.Persistence;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace ProjectTracker.Infrastructure;

public static class DependencyInjection
{
    // Signature modifiée pour accepter directement la chaîne de connexion (string)
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString) // Prend maintenant la connectionString au lieu de IConfiguration
    {
        // DbContext MySQL (Aspire-compatible)
        // Utilise la chaîne de connexion passée en argument, au lieu de la récupérer via IConfiguration
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string must be provided.");
        }

        services.AddDbContext<ProjectDbContext>(options =>
        {
            options.UseMySql(
                connectionString,
                new MySqlServerVersion(new Version(8, 0, 36)),
                mySqlOptions => mySqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd: null));
        });

        // UnitOfWork & Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Validators
        services.AddScoped<IProjectValidator, ProjectValidator>();
        services.AddScoped<ITaskValidator, TaskValidator>();

        return services;
    }
}
