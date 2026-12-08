using DonationHub.Domain.Results;
using MediatR;
using DonationHub.Application.Features.Donations.Common;

namespace DonationHub.Application.Features.Donations.Commands.AddDonataion
{
    public record AddDonationCommand(
        Guid campaignId,
        Guid donorUserId,
        decimal donationAmount
     ): IRequest<Result<DonationListDto>>;
}
