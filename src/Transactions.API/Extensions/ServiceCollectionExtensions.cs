using Microsoft.Extensions.Diagnostics.HealthChecks;
using MongoDB.Driver;
using Transactions.API.Configuration;
using Transactions.API.Repositories;
using Transactions.API.Services;

namespace Transactions.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMongoDb(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>() 
            ?? new DatabaseSettings();
        
        services.Configure<DatabaseSettings>(configuration.GetSection("DatabaseSettings"));
        
        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.DatabaseName);
        
        services.AddSingleton<IMongoDatabase>(database);
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        
        return services;
    }

    public static IServiceCollection AddRabbitMq(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RabbitMqSettings>(configuration.GetSection("RabbitMqSettings"));
        services.AddSingleton<IMessagePublisher, RabbitMqMessagePublisher>();
        
        return services;
    }

    public static IServiceCollection AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        var dbSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>() 
            ?? new DatabaseSettings();

        services.AddHealthChecks()
            .AddCheck<MongoDbHealthCheck>("mongodb", tags: new[] { "db", "mongodb" });

        return services;
    }
}

public class MongoDbHealthCheck : IHealthCheck
{
    private readonly string _connectionString;

    public MongoDbHealthCheck(IConfiguration configuration)
    {
        var dbSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>() 
            ?? new DatabaseSettings();
        _connectionString = dbSettings.ConnectionString;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var client = new MongoClient(_connectionString);
            await client.ListDatabaseNamesAsync(cancellationToken);
            return HealthCheckResult.Healthy("MongoDB is available");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("MongoDB is unavailable", ex);
        }
    }
}

