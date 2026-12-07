using Asp.Versioning;
using DonationHub.API.Dtos.Auth;
using DonationHub.API.Dtos.Donations;
using DonationHub.Application.Features.Auth.Commands.CreateStaff;
using DonationHub.Application.Features.Donations.Queries.GetAllDonations;
using DonationHub.Shared.Localization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace DonationHub.API.Controllers
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController(
        ISender _mediator,
        IStringLocalizer<SharedResources> localizer) : APIBaseController(localizer)
    {
        [HttpGet("donations")]
        public async Task<IActionResult> GetDonations(
            [FromQuery] GetDonationQueryParams queryParams,
            CancellationToken ct = default)
        {
            var query = new GetAllDonationsQuery(queryParams.page, queryParams.pageSize, 
                                                 queryParams.status, queryParams.campaignId, 
                                                 queryParams.donorId, queryParams.from, queryParams.to);
            var result = await _mediator.Send(query, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);
            return Ok(result.Value);
        }

        [HttpPost("staff")]
        public async Task<IActionResult> CreateStaffUser(CreateStaffUserDto dto,
                                                         CancellationToken ct)
        {
            var command = new CreateStaffCommand(dto.Email, dto.Password, dto.FullName, 
                dto.UserName, dto.PreferredLanguage, dto.Role);
            var result = await _mediator.Send(command, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);
            return Ok(result.Value);
        }

    }
}
