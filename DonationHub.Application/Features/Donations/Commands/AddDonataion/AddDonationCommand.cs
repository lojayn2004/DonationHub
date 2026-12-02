using DonationHub.Domain.Models.Shared;
using DonationHub.Domain.Results;
using MediatR;

namespace DonationHub.Application.Features.Donations.Commands.AddDonataion
{
    public record AddDonationCommand(
        Guid campaignId,
        Guid donorUserId,
        decimal donationAmount
     ): IRequest<Result>
    {
    }
}
