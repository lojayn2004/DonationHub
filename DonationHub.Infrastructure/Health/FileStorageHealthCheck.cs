using DonationHub.Shared.Options;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace DonationHub.Infrastructure.Health
{

    public sealed class FileStorageHealthCheck : IHealthCheck
    {
        private readonly FileStorageOptions _options;

        public FileStorageHealthCheck(IOptions<FileStorageOptions> options)
            => _options = options.Value;

        // tests that the write access to the storage folder is valid 
        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var testFile = Path.Combine(_options.BasePath, $".healthcheck-{Guid.NewGuid():N}.tmp");

            try
            {
                Directory.CreateDirectory(_options.BasePath);
                await File.WriteAllTextAsync(testFile, "ok", cancellationToken);
                return HealthCheckResult.Healthy("File storage is writable.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("File storage is not writable.", ex);
            }
            finally
            {
                try { if (File.Exists(testFile)) File.Delete(testFile); } catch {  }
            }
        }
    }
}