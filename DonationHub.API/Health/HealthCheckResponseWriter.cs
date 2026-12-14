
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DonationHub.API.HealthChecks
{

    public static class HealthCheckResponseWriter
    {
        public static Task WriteAsync(HttpContext context, HealthReport report)
        {
            var response = new
            {
                status = report.Status.ToString(),
                totalDurationMs = (long)report.TotalDuration.TotalMilliseconds,
                checks = report.Entries.Select(e => new
                {
                    name = e.Key,
                    status = e.Value.Status.ToString(),
                    durationMs = (long)e.Value.Duration.TotalMilliseconds
                })
            };

            return context.Response.WriteAsJsonAsync(response);
        }
    }

}