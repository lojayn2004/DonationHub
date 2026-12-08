
using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Common.Dtos;
using DonationHub.Application.Common.Helpers;
using DonationHub.Application.Features.Campaigns.Common;
using DonationHub.Application.Features.Campaigns.Specifications;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Results;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Queries.GetMyCampaigns
{
    public sealed class GetMyCampaignsQueryHandler(
        IQuery<Campaign, MainInfoCampginDto> query,
        ICurrentUser currentUser,
        ICurrentLanguage currentLanguage,
        TimeProvider timeProvider
       
        )
        : IRequestHandler<GetMyCampaignsQuery, Result<PagedList<MainInfoCampginDto>>>
    {
        public async Task<Result<PagedList<MainInfoCampginDto>>> Handle(
            GetMyCampaignsQuery request,
            CancellationToken cancellationToken)
        {
            var status = EnumFilterParser.Parse<CampaignStatus>(request.Status);
            var paged = await query.GetPagedAsync(new CampaignListSpecification(
                timeProvider,
                request.Page,
                request.PageSize,
                currentLanguage.IsArabic,
                ownerId: currentUser.UserId,
                categoryId: request.CategoryId,
                status: status,
                search: request.Search?.Trim(),
                sortBy: request.SortBy,
                descending: request.Descending), cancellationToken);

            paged.Items = paged.Items
                .Select(campaign => campaign.ToLanguageResult(isAdmin: false, currentLanguage.IsArabic))
                .ToList();
            return Result<PagedList<MainInfoCampginDto>>.Success(paged);
        }
    }
}
