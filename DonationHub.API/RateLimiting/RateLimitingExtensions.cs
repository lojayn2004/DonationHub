using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.RateLimiting;
using DonationHub.Application.Common.Dtos;
using DonationHub.Shared.Localization;
using DonationHub.Shared.Options;
using Microsoft.Extensions.Localization;

namespace DonationHub.API.RateLimiting
{

    public static class RateLimitingExtensions
    {
        private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public static IServiceCollection AddDonationHubRateLimiting(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var limits = configuration.GetSection(RateLimitOptions.SectionName).Get<RateLimitOptions>()
                ?? new RateLimitOptions();

            services.AddRateLimiter(options =>
            {
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                    CreateLimiter(GetClientIp(context), limits.GlobalRequestsPerMinute));

                // Add a policy for the Auth endpoints
                options.AddPolicy(RateLimitPolicies.Auth, context =>
                    CreateLimiter(GetClientIp(context), limits.AuthRequestsPerMinute));

                // Add a policy for the Donations endpoints
                options.AddPolicy(RateLimitPolicies.Donations, context =>
                {
                    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? context.User.FindFirstValue("sub");

                    var partitionKey = userId is null ? GetClientIp(context) : $"user:{userId}";
                    return CreateLimiter(partitionKey, limits.DonationsRequestsPerMinute);
                });

                // handle rejected requests responses 
                options.OnRejected = async (rejection, cancellationToken) =>
                {
                    var context = rejection.HttpContext;
                    var localizer = context.RequestServices
                        .GetRequiredService<IStringLocalizer<SharedResources>>();
                    var retryAfter = rejection.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfterValue)
                        ? retryAfterValue
                        : Window;

                    context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.Response.Headers.RetryAfter = Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds))
                        .ToString(CultureInfo.InvariantCulture);

                    var problemDetails = new ProblemDetailsDto
                    {
                        Title = localizer["Common.RateLimited"],
                        Code = "Common.RateLimited",
                        Status = StatusCodes.Status429TooManyRequests,
                        TraceId = context.TraceIdentifier,
                        Type = "https://httpstatuses.io/429"
                    };

                    context.Response.ContentType = "application/problem+json";
                    await JsonSerializer.SerializeAsync(
                        context.Response.Body,
                        problemDetails,
                        JsonOptions,
                        cancellationToken: cancellationToken);
                };
            });

            return services;
        }

        private static RateLimitPartition<string> CreateLimiter(string partitionKey, int permitLimit) =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey,
                _ => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = permitLimit,
                    QueueLimit = 0,
                    Window = Window
                });

        private static string GetClientIp(HttpContext context) =>
               context.Connection.RemoteIpAddress?.ToString()
               ?? throw new InvalidOperationException("Unable to determine client IP address.");
    }

}