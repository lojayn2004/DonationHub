using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Donations.Common;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Models.Donations;
using DonationHub.Domain.Models.Shared;
using DonationHub.Domain.Results;
using DonationHub.Domain.Results.Errors;
using DonationHub.Shared.Options;
using MediatR;
using Microsoft.Extensions.Options;

namespace DonationHub.Application.Features.Donations.Commands.AddDonataion
{
    public class AddDontaionCommandHandler(
        IUnitOfWork _unitOfWork,
        IOptions<DonationOptions> _options,
        IJobSchedular _jobs,
        TimeProvider _timeProvider): IRequestHandler<AddDonationCommand, Result<DonationListDto>>
    {
        public async Task<Result<DonationListDto>> Handle(AddDonationCommand request,
            CancellationToken cancellationToken)
        {
            var donationsRepo = _unitOfWork.GetRepository<Donation>();
            var campaignsRepo = _unitOfWork.GetRepository<Campaign>();
            // check if campaign exists 
            var campaign = await campaignsRepo.GetByIdAsync(request.campaignId, cancellationToken);
            if (campaign == null)
                return Result<DonationListDto>.Failure(CampaignErrors.NotFound);
            // check if campaign is active
            if (campaign.IsActive(_timeProvider.GetUtcNow()) == false)
                return Result<DonationListDto>.Failure(CampaignErrors.NotActive);

            // create a donation 
            var donationResult = Donation.Create(
                request.campaignId,
                request.donorUserId,
                new Money(request.donationAmount, campaign.GoalAmount.Currency),
                _options.Value.MinAmount,
                _options.Value.MaxAmount,
                _timeProvider.GetUtcNow()
            );

            if (!donationResult.IsSuccess)
                return Result<DonationListDto>.Failure(donationResult.Error!);

            donationsRepo.Add(donationResult.Value!);

            var saveResult = await _unitOfWork.SavaChangesAsync(cancellationToken);
            if (!saveResult.IsSuccess)
                return Result<DonationListDto>.Failure(saveResult.Error!);

            var donation = donationResult.Value!;


            _jobs.EnqueueDonationReceipt(donation.Id);

            return Result<DonationListDto>.Success(new DonationListDto
            {
                Id = donation.Id,
                CampaignId = donation.CampaignId,
                CampaignTitle = campaign.TitleEn,
                DonorUserId = donation.DonorUserId,
                Amount = donation.Amount.Amount,
                Status = donation.DonationStatus,
                CreatedAt = donation.CreatedAt,
                CompletedAt = donation.CompletedAt
            });
        }
    }
}
