using System.Linq.Expressions;
using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Common.Dtos;
using DonationHub.Application.Features.Donations.Common;
using DonationHub.Domain.Models.Donations;

namespace DonationHub.Application.Features.Donations.Specifications
{
    public sealed class DonationsPagedSpecification : Specification<Donation, DonationListDto>
    {
        public DonationsPagedSpecification(
            int page,
            int pageSize,
            Guid? donorId = null,
            Guid? campaignId = null,
            DonationStatus? status = null,
            DateTimeOffset? from = null,
            DateTimeOffset? to = null)
            : base(BuildCriteria(donorId, campaignId, status, from, to))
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
            ApplyPaging(page, pageSize);
            ApplyOrderBy(donation => donation.CreatedAt, descending: true);
        }

        private static Expression<Func<Donation, bool>> BuildCriteria(
            Guid? donorId,
            Guid? campaignId,
            DonationStatus? status,
            DateTimeOffset? from,
            DateTimeOffset? to)
        {
            return donation =>
                (!donorId.HasValue || donation.DonorUserId == donorId.Value) &&
                (!campaignId.HasValue || donation.CampaignId == campaignId.Value) &&
                (!status.HasValue || donation.DonationStatus == status.Value) &&
                (!from.HasValue || donation.CreatedAt >= from.Value) &&
                (!to.HasValue || donation.CreatedAt <= to.Value);
        }
    }
}
