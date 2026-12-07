using Asp.Versioning;
using DonationHub.API.Dtos.Donations;
using DonationHub.Application.Features.Donations.Queries.GetMyDonations;
using DonationHub.Shared.Localization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace DonationHub.API.Controllers
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/donations")]
    [Authorize]
    public sealed class DonationsController(
        ISender mediator,
        IStringLocalizer<SharedResources> localizer) : APIBaseController(localizer)
    {
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine(
            [FromQuery] GetDonationQueryParams queryParams,
            CancellationToken cancellationToken = default)
        {
            var query = new GetMyDonationsQuery(queryParams.page, queryParams.pageSize, queryParams.status);
            var result = await mediator.Send(query, cancellationToken);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);
            return Ok(result.Value);
        }
    }
}
