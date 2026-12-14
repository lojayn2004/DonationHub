using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using DonationHub.Infrastructure.Health;

namespace DonationHub.Infrastructure
{
    public static class HealthCheckExtensions
    {
        public const string ReadyTag = "ready";

        public static IServiceCollection AddHealthChecksServices(
            this IServiceCollection services, IConfiguration configuration)
        {
            var sqlConnection = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Missing SQL connection string.");
            var redisConnection = configuration.GetSection("Redis")["Configuration"]
                ?? throw new InvalidOperationException("Missing Redis connection string.");

            services.AddHealthChecks()
                .AddSqlServer(
                    connectionString: sqlConnection,
                    name: "sqlserver",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new[] { ReadyTag })
                .AddRedis(
                    redisConnectionString: redisConnection,
                    name: "redis",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new[] { ReadyTag })
                .AddCheck<FileStorageHealthCheck>(
                    name: "file-storage",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new[] { ReadyTag });

            return services;
        }
    }
}
