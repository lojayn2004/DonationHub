using DonationHub.API.Dtos.Auth;
using DonationHub.Application.Features.Auth.Commands.CreateStaff;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using DonationHub.Shared.Localization;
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
