using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Donations.Common;
using DonationHub.Domain.Models.Donations;

namespace DonationHub.Application.Features.Donations.Specifications
{
    public sealed class DonationByIdSpecification : Specification<Donation, DonationListDto>
    {
        public DonationByIdSpecification(Guid donorId, bool isAdmin)
            : base(donation => isAdmin || donation.DonorUserId == donorId)
        {
            Projection = donation => new DonationListDto
            {
                Id = donation.Id,
                CampaignId = donation.CampaignId,
                CampaignTitle = donation.Campaign.TitleEn,
                DonorUserId = donation.DonorUserId,
                Amount = donation.Amount.Amount,
                Status = donation.DonationStatus,
                CreatedAt = donation.CreatedAt,
                CompletedAt = donation.CompletedAt
            };
        }
    }
}
