using DonationHub.API.Authorization;
using DonationHub.API.Dtos.Campaigns;
using DonationHub.Application.Features.Campaigns.Commands.CreateCampaign;
using DonationHub.Application.Features.Campaigns.Commands.DeleteCampaign;
using DonationHub.Application.Features.Campaigns.Commands.UpdateCampaign;
using DonationHub.Application.Features.Campaigns.Commands.UpdateCampaignStatus;
using DonationHub.Application.Features.Campaigns.Queries.GetActiveCampaigns;
using DonationHub.Application.Features.Campaigns.Queries.GetCampaignById;
using DonationHub.Application.Features.Campaigns.Queries.GetSuccessStories;
using DonationHub.Application.Features.Campaigns.Queries.GetMyCampaigns;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Asp.Versioning;
using DonationHub.Shared.Localization;
using Microsoft.Extensions.Localization;
using DonationHub.API.Dtos.Donations;
using DonationHub.Application.Features.Donations.Commands.AddDonataion;

namespace DonationHub.API.Controllers
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/campaign")]
    public class CampaignsController(
        ISender _mediator,
        IStringLocalizer<SharedResources> localizer) : APIBaseController(localizer)
    {
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        {
            var query = new GetCampaignById(id, base.IsAdminOrCampaignManager);

            var result = await _mediator.Send(query, ct);

            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);

            return Ok(result.Value!);
        }


        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] GetCampaigQueryParams queryParams,
            CancellationToken ct = default)
        {
            var query = new GetActiveCampaignsQuery(base.IsAdminOrCampaignManager, queryParams.page,
                queryParams.pageSize, queryParams.search, queryParams.categoryId, queryParams.status, 
                queryParams.sortBy, queryParams.descending);

            var result = await _mediator.Send(query, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);

            return Ok(result.Value!);
        }

        [HttpGet("success-stories")]
        public async Task<IActionResult> GetSuccessStories(
             [FromQuery] GetCampaigQueryParams queryParams,
            CancellationToken ct = default)
        {
            var query = new GetSuccessStoriesQuery(base.IsAdminOrCampaignManager, queryParams.page,
                queryParams.pageSize, queryParams.search, queryParams.categoryId, queryParams.sortBy, queryParams.descending);

            var result = await _mediator.Send(query, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);

            return Ok(result.Value!);
        }

        [HttpGet("mine")]
        [Authorize]
        public async Task<IActionResult> GetMine(
            [FromQuery] GetCampaigQueryParams queryParams,
            CancellationToken ct = default)
        {
            var result = await _mediator.Send(new GetMyCampaignsQuery(
                queryParams.page, queryParams.pageSize, queryParams.search, queryParams.categoryId, queryParams.status, queryParams.sortBy, queryParams.descending), ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);
            return Ok(result.Value);
        }



        [HttpPost]
        [Authorize(Policy = Policies.CanManageCampaigns)]
        public async Task<IActionResult> Create(CreateCampaignDto request, CancellationToken ct)
        {
            var userId = new Guid(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var createCampaignCommand =
                new CreateCampaignCommand(request.TitleAr, request.TitleEn, request.DescriptionAr, request.DescriptionEn,
                request.GoalAmount, request.GoalCurrency, request.EndDate, request.CategoryId, userId);

            var result = await _mediator.Send(createCampaignCommand, ct);

            if (!result.IsSuccess)
                return GetProblemResult(result.Error);

            return Created($"/api/v1/campaign/{result.Value!.Id}", result.Value);



        }


        [HttpPut("{id:guid}")]
        [Authorize(Policy = Policies.CanManageCampaigns)]

        public async Task<IActionResult> Update(UpdateCampaignCommand request, Guid id, CancellationToken ct)
        {
            var command = new UpdateCampaignCommand(id, request.titleAr,
                request.titleEn,
                request.descAr,
                request.descEn, request.goalAmount, request.endDate, request.categoryId, request.rowVersion);

            var result = await _mediator.Send(command, ct);
            
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);

            return Ok();


        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Policies.CanManageCampaigns)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var command = new DeleteCampaignCommand(id);

            var result = await _mediator.Send(command, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);

            return NoContent();
        }

       

        [HttpPatch("{id:guid}")]
        [Authorize(Policy = Policies.CanManageCampaigns)]
        public async Task<IActionResult> Update(Guid id, UpdateStatusDto updateStatusDto, CancellationToken ct)
        {

            var command = new UpdateCampaignStatusCommand(id, updateStatusDto.status, updateStatusDto.rowVersion);
            var result = await _mediator.Send(command, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);

            return Ok();
        }

        

        [HttpPost("{campaignId:guid}/donations")]
        [Authorize(Roles = $"{Roles.Donor},{Roles.CampaignManager},{Roles.Admin}")]
        public async Task<IActionResult> Create(
            Guid campaignId,
            [FromBody] CreateDonationRequest request,
            CancellationToken cancellationToken)
        {
            var userId = new Guid(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _mediator.Send(
                new AddDonationCommand(campaignId, userId, request.Amount),
                cancellationToken);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error!);

            return Created($"/api/v1/donations/{result.Value!.Id}", result.Value);
        }

      

    }
}
