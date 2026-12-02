using DonationHub.Application.Features.Campaigns;
using DonationHub.Domain.Models.Campaigns;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace DonationHub.API.Authorization
{
   

    public class CampaignOwnershipHandler
        : AuthorizationHandler<CampaignOwnershipRequirement, Campaign>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            CampaignOwnershipRequirement requirement,
            Campaign campaign)
        {
           
            if (context.User.IsInRole(Roles.Admin))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            
            if (!context.User.IsInRole(Roles.CampaignManager))
                return Task.CompletedTask;


            var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (Guid.TryParse(userIdClaim, out var userId) && campaign.CreatedByUserId == userId)
                context.Succeed(requirement);

            return Task.CompletedTask;   
        }
    }
}
