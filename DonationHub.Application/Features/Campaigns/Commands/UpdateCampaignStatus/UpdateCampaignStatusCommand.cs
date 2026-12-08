using DonationHub.Domain.Results;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Commands.UpdateCampaignStatus
{
    public record UpdateCampaignStatusCommand(Guid campaignId, string status, byte[] rowVersion) :
        IRequest<Result>
    {
    }
}
