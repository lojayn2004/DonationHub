

using DonationHub.Application.Common.Contracts;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Models.Donations;
using DonationHub.Domain.Results;
using DonationHub.Domain.Results.Errors;
using MediatR;

namespace DonationHub.Application.Features.Donations.Commands.MarkDonationAsSucceeded
{
    public class MarkDonationAsSucceededCommandHandler(IUnitOfWork _unitOfWork,
    
        TimeProvider _timeProvider) : IRequestHandler<MarkDonationAsSucceededCommand, Result>
    {
        public async Task<Result> Handle(MarkDonationAsSucceededCommand request, CancellationToken cancellationToken)
        {
            var dontaionsRepo = _unitOfWork.GetRepository<Donation>();
            var campaignsRepo = _unitOfWork.GetRepository<Campaign>();

            var donation = await dontaionsRepo.GetByIdAsync(request.DonationId, cancellationToken);
        
            if(donation == null) 
                return Result.Failure(DonationErrors.NotFound);

            var updateResult =
                donation.UpdateStatus(DonationStatus.SUCCEEDED, _timeProvider.GetUtcNow());

            if(!updateResult.IsSuccess)
                return Result.Failure(updateResult.Error);

            var campaign = await campaignsRepo.GetByIdAsync(donation.CampaignId, cancellationToken);

            var addDonationToCampaignResult = campaign.AddDonation(donation,
                _timeProvider.GetUtcNow());

            if (!addDonationToCampaignResult.IsSuccess)
                return Result.Failure(addDonationToCampaignResult.Error);
            return Result.Success();


        }
    }
}
