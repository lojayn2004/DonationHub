using DonationHub.Domain.Results;
using Microsoft.AspNetCore.Mvc;
using DonationHub.Application.Common.Dtos;
using DonationHub.Shared.Localization;
using Microsoft.Extensions.Localization;

namespace DonationHub.API.Controllers
{
    public class APIBaseController(IStringLocalizer<SharedResources> localizer): ControllerBase
    {
        protected bool IsAdminOrCampaignManager =>
            HttpContext?.User.IsInRole("Admin") == true ||
            HttpContext?.User.IsInRole("CampaignManager") == true;


        protected IActionResult GetProblemResult(Error error)
        {
            var errorDetails = error as ErrorDetails;



            var problemDetails = new ProblemDetailsDto()
            {
                Title = Localize(error.Code, error.Message),
                Code = error.Code,
                TraceId = HttpContext.TraceIdentifier,
                Status = (int) error.Type,
                Type = $"https://httpstatuses.io/{(int) error.Type}"

            };
            if(errorDetails is not null)
            {
                problemDetails.Errors = errorDetails.Details;
            }
            return new ObjectResult(problemDetails)
            {
                StatusCode = (int)error.Type,
                ContentTypes = { "application/problem+json" }
            };


        }

        protected string Localize(string key, string? fallback = null)
        {
            var value = localizer[key];
            return value.ResourceNotFound ? fallback ?? key : value.Value;
        }
    }

   
}
