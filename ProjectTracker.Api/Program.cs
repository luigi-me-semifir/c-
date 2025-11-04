using Microsoft.EntityFrameworkCore;
using ProjectTracker.Application;
using ProjectTracker.Infrastructure;
using ProjectTracker.Infrastructure.Persistence;
using ProjectTracker.Api.Middleware;
using Microsoft.Extensions.Configuration; // Ensure this is present, though it usually is

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ProjectTracker API v2",
        Version = "v2",
        Description = "API hexagonale avec enums, exceptions métier, AutoMapper, pagination"
    });
});

// Infrastructure & Application
// Aspire expose automatiquement les secrets et connexions via configuration
var connectionString = builder.Configuration.GetConnectionString("mysql")
    ?? throw new InvalidOperationException("Connection string not provided by Aspire.");

// Création de la chaîne pour la connexion
var connBuilder = new MySqlConnector.MySqlConnectionStringBuilder(connectionString);
connBuilder.Database = "app"; //  DB "app" est sélectionnée
connBuilder.AllowPublicKeyRetrieval = true;
connBuilder.SslMode = MySqlConnector.MySqlSslMode.None;
connectionString = connBuilder.ToString();
// Passe la chaîne récupérée à AddInfrastructure (Retour à l'argument unique)
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddApplication();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// Database migration
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ProjectDbContext>();
    dbContext.Database.Migrate();
}

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
