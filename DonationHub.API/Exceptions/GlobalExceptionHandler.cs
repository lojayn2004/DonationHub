using DonationHub.Application.Common.Dtos;
using DonationHub.Shared.Localization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Localization;

namespace DonationHub.API.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IStringLocalizer<SharedResources> _localizer;

        public GlobalExceptionHandler(
           ILogger<GlobalExceptionHandler> logger,
           IStringLocalizer<SharedResources> localizer)
        {
            _logger = logger;
            _localizer = localizer;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext context,
                                                    Exception exception, 
                                                    CancellationToken cancellationToken)
        {
            _logger.LogError(exception,
                     "Exception Ocuured: {Message}",
                     exception.Message);

            var problemDetails = new ProblemDetailsDto
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = _localizer["Common.UnexpectedError"],
                TraceId = context.TraceIdentifier,
                Code = "Server Error",
                Type = $"https://httpstatuses.io/500"

            };
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
