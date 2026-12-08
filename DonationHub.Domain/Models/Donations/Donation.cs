using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Models.Shared;
using DonationHub.Domain.Results;
using DonationHub.Domain.Results.Errors;

namespace DonationHub.Domain.Models.Donations
{
    public class Donation: BaseEntity
    {

        public Money Amount { get; private set; }

        public DonationStatus DonationStatus { get; private set; }

        public DateTimeOffset? CompletedAt { get; private set; }

        public string? FaliureReson { get; private set; }

        public string? ReceiptNumber { get; private set; }

        public string? ReceiptFileName { get; private set; }

        public Guid CampaignId { get; private set; }
        public Campaign Campaign { get; private set; }

        public Guid DonorUserId { get; private set; }

        public static Result<Donation> Create(Guid campaignId,
                                     Guid donorUserId,
                                     Money donationAmount,
        decimal minAmount,
        decimal maxAmount,
                                     DateTimeOffset utcNow)
        {
            if (donationAmount.Amount < minAmount || donationAmount.Amount > maxAmount)
                return Result<Donation>.Failure(DonationErrors.AmountOutOfRange);


            return Result<Donation>.Success(new Donation
            {
                Id = Guid.NewGuid(),
                CampaignId = campaignId,
                DonorUserId = donorUserId,
                Amount = donationAmount,
                DonationStatus = DonationStatus.PENDING,
                CreatedAt = utcNow
            });
        }

        public Result UpdateStatus(DonationStatus status, DateTimeOffset? completedAt = null)
        {
            if (DonationStatus != DonationStatus.PENDING)
                return Result.Failure(DonationErrors.InValidState);

           
            DonationStatus = status;
            CompletedAt = completedAt;
            if (DonationStatus == DonationStatus.SUCCEEDED)
                ReceiptNumber = GenerateReceiptNumber(DateTimeOffset.UtcNow);
            return Result.Success();
        }


        private string GenerateReceiptNumber(DateTimeOffset utcNow)
        {
            
            long seq = 1; // TODO: Implement a sequence generator to ensure unique receipt numbers

            return $"DN-{utcNow.Year}-{seq:D6}";
        }
    


    }
}
