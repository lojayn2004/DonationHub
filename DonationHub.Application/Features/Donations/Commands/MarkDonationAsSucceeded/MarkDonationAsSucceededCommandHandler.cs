

using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Common.Helpers;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Models.Donations;
using DonationHub.Domain.Results;
using DonationHub.Domain.Results.Errors;
using MediatR;

namespace DonationHub.Application.Features.Donations.Commands.MarkDonationAsSucceeded
{
    public class MarkDonationAsSucceededCommandHandler(IUnitOfWork _unitOfWork,
        TimeProvider _timeProvider,
        ISequenceGenerator _seqGenerator,
         IJobSchedular _jobs,
        ICacheService? _cache = null) : IRequestHandler<MarkDonationAsSucceededCommand, Result>
    {
        public async Task<Result> Handle(MarkDonationAsSucceededCommand request, CancellationToken cancellationToken)
        {
            var donationsRepo = _unitOfWork.GetRepository<Donation>();
            var campaignsRepo = _unitOfWork.GetRepository<Campaign>();


            // check if donation exists
            var donation = await donationsRepo.GetByIdAsync(request.DonationId, cancellationToken);
            if (donation == null)
                return Result.Failure(DonationErrors.NotFound);

            // check if campaign exists
            var campaign = await campaignsRepo.GetByIdAsync(donation.CampaignId, cancellationToken);
            if (campaign == null)
                return Result.Failure(CampaignErrors.NotFound);

            // update the status to succeeded and set the completed at date
            var updateResult = donation.UpdateStatus(DonationStatus.SUCCEEDED, _timeProvider.GetUtcNow());
            if (!updateResult.IsSuccess)
                return Result.Failure(updateResult.Error!);
            // generate receipt number
            var receiptSequence = await _seqGenerator.GetRecieptSequenceAsync(cancellationToken);
            donation.GenerateReceiptNumber(_timeProvider.GetUtcNow(), receiptSequence);

            // add the donation to the campaign and update the raised amount
            var addDonationResult = campaign.AddDonation(donation, _timeProvider.GetUtcNow());
            if (!addDonationResult.IsSuccess)
            {
                if (addDonationResult.Error == CampaignErrors.NotActive)
                {
                    // log: in sprint 4 that the campaign is not active, but we still want to mark the donation as succeeded
                    return Result.Success();
                }
                return Result.Failure(addDonationResult.Error!);
            }

            var saveResult = await _unitOfWork.SavaChangesAsync(cancellationToken);
            if (!saveResult.IsSuccess)
            {
                return Result.Failure(saveResult.Error!);

            }
            if (_cache != null)
                await _cache.InvalidateAsync(CacheScopes.Campaigns, cancellationToken);


            _jobs.EnqueueDonationReceipt(donation.Id);




            return Result.Success();
        }
    }
}
