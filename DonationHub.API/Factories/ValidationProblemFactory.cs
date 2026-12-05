using DonationHub.Application.Common.Dtos;
using DonationHub.Shared.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Localization;

namespace DonationHub.API.Factories
{
    public class ValidationProblemFactory
    {

        public static IActionResult Create(ActionContext context)
        {
            var localizer = context.HttpContext.RequestServices
                .GetRequiredService<IStringLocalizer<SharedResources>>();

            NormalizeJsonErrors(context.ModelState, localizer);

            var details = context.ModelState
                .Where(kv => kv.Value?.Errors.Count > 0)
                .ToDictionary(
                    kv => kv.Key,
                    kv => kv.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            var problemDetails = new ProblemDetailsDto
            {
                Title = localizer["Validation.Title"].Value,
                Code = "ValidationFailed",
                TraceId = context.HttpContext.TraceIdentifier,
                Status = StatusCodes.Status400BadRequest,
                Type = "https://httpstatuses.io/400",
                Errors = details
            };

            return new ObjectResult(problemDetails)
            {
                StatusCode = StatusCodes.Status400BadRequest,
                ContentTypes = { "application/problem+json" }
            };

        }




        private static void NormalizeJsonErrors(
            ModelStateDictionary modelState,
            IStringLocalizer<SharedResources> localizer)
        {
            var jsonKeys = modelState.Keys
                .Where(k => k.StartsWith("$."))
                .ToList();

            foreach (var key in jsonKeys)
            {
                var fieldName = key.Substring(2);
                modelState.Remove(key);
                modelState.AddModelError(fieldName, localizer["Validation.Invalid"].Value);
            }
        }
    }
}

