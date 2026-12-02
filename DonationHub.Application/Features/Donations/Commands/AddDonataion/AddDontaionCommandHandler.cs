using DonationHub.Application.Common.Contracts;
using DonationHub.Domain.Results;
using DonationHub.Shared.Options;
using MediatR;
using Microsoft.Extensions.Options;
using DonationHub.Domain.Models.Donations;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Results.Errors;
using DonationHub.Domain.Models.Shared;

namespace DonationHub.Application.Features.Donations.Commands.AddDonataion
{
    public class AddDontaionCommandHandler(
        IUnitOfWork _unitOfWork,
        IOptions<DonationOptions> _options, 
        TimeProvider _timeProvider): IRequestHandler<AddDonationCommand, Result>
    {
        public async Task<Result> Handle(AddDonationCommand request,
            CancellationToken cancellationToken)
        {
            var dontaionsRepo = _unitOfWork.GetRepository<Donation>();

            var campaignsRepo = _unitOfWork.GetRepository<Campaign>();
            var campaign = await campaignsRepo.GetByIdAsync(request.campaignId, cancellationToken);
            if(campaign == null) 
                return Result.Failure(CampaignErrors.NotFound);
            var dontaionResult = Donation.Create(
                request.campaignId,
                request.donorUserId,
                new Money(request.donationAmount,
                campaign.GoalAmount.Currency),
                (int)_options.Value.MinAmount,
                (int)_options.Value.MaxAmount,
                _timeProvider.GetUtcNow()
            );

            if(!dontaionResult.IsSuccess)
                return Result.Failure(dontaionResult.Error);

            dontaionsRepo.Add(dontaionResult.Value);

            await _unitOfWork.SavaChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
