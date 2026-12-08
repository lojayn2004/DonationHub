using System.Linq.Expressions;
using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Campaigns.Common;
using DonationHub.Domain.Models.Campaigns;

namespace DonationHub.Application.Features.Campaigns.Specifications
{
    public sealed class CampaignListSpecification : Specification<Campaign, MainInfoCampginDto>
    {
        public CampaignListSpecification(
            TimeProvider timeProvider,
            int page,
            int pageSize,
            bool isArabic,
            Guid? ownerId = null,
            Guid? categoryId = null,
            CampaignStatus? status = null,
            string? search = null,
            string? sortBy = null,
            bool descending = true)
            : base(BuildCriteria(isArabic, ownerId, categoryId, status, search))
        {
            Projection = campaign => new MainInfoCampginDto
            {
                Id = campaign.Id,
                TitleAr = campaign.TitleAr,
                TitleEn = campaign.TitleEn,
                DescriptionAr = campaign.DescriptionAr,
                DescriptionEn = campaign.DescriptionEn,
                GoalAmount = campaign.GoalAmount.Amount,
                RaisedAmount = campaign.RaisedAmount.Amount,
                EndDate = campaign.EndDate,
                ProgressPercent = campaign.ProgressPercent,
                DaysLeft = campaign.SetDaysLeft(timeProvider.GetUtcNow())
            };

            ApplyPaging(page, pageSize);

            switch (sortBy?.Trim().ToLowerInvariant())
            {
                case "enddate":
                    ApplyOrderBy(campaign => campaign.EndDate, descending);
                    break;
                case "raisedamount":
                    ApplyOrderBy(campaign => campaign.RaisedAmount.Amount, descending);
                    break;
                case "createdat":
                    ApplyOrderBy(campaign => campaign.CreatedAt, descending);
                    break;
            }
        }

        private static Expression<Func<Campaign, bool>> BuildCriteria(
            bool isArabic,
            Guid? ownerId,
            Guid? categoryId,
            CampaignStatus? status,
            string? search)
        {
            var searchText = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
            var searchAr = isArabic ? searchText : null;
            var searchEn = isArabic ? null : searchText;
            return campaign =>
                (!ownerId.HasValue || campaign.CreatedByUserId == ownerId.Value) &&
                (!categoryId.HasValue || campaign.CategoryId == categoryId.Value) &&
                (!status.HasValue || campaign.CampaignStatus == status.Value) &&
                (searchAr == null || campaign.TitleAr.Contains(searchAr)) &&
                (searchEn == null || campaign.TitleEn.Contains(searchEn));
        }
    }
}
