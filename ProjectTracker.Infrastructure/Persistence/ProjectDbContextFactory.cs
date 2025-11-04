using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using MySqlConnector;

namespace ProjectTracker.Infrastructure.Persistence;

public class ProjectDbContextFactory : IDesignTimeDbContextFactory<ProjectDbContext>
{
    public ProjectDbContext CreateDbContext(string[] args)
    {
        // Récupérer la connection string
        var connectionString = "Server=localhost;Port=56369;User ID=root;Password=j)xEp49}tETE76SG)28Mtb;Database=app;SSL Mode=None;Allow Public Key Retrieval=True";

        // Builder la connection string comme dans Program.cs
        var connBuilder = new MySqlConnectionStringBuilder(connectionString);
        connBuilder.Database = "app";
        connBuilder.AllowPublicKeyRetrieval = true;
        connBuilder.SslMode = MySqlSslMode.None;

        var optionsBuilder = new DbContextOptionsBuilder<ProjectDbContext>();
        optionsBuilder.UseMySql(
            connBuilder.ToString(),
            new MySqlServerVersion(new Version(8, 0, 36)));

        return new ProjectDbContext(optionsBuilder.Options);
    }
}