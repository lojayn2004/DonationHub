using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Common.Dtos;
using DonationHub.Application.Features.Campaigns.Common;
using DonationHub.Application.Features.Campaigns.Specifications;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Results;
using MediatR;
using DonationHub.Shared.Options;
using Microsoft.Extensions.Options;
using DonationHub.Application.Common.Helpers;

namespace DonationHub.Application.Features.Campaigns.Queries.GetActiveCampaigns
{
    public class GetActiveCampaignsQueryHandler(
        IQuery<Campaign, MainInfoCampginDto> _query,
        ICurrentLanguage _lang,
        TimeProvider _timeProvider,
        ICacheService? _cache = null,
        IOptions<CacheOptions>? _cacheOptions = null)
        : IRequestHandler<GetActiveCampaignsQuery, Result<PagedList<MainInfoCampginDto>>>
    {
        public async Task<Result<PagedList<MainInfoCampginDto>>> Handle(
            GetActiveCampaignsQuery request,
            CancellationToken cancellationToken)
        {

            var (page, pageSize) = (request.page, request.pageSize);
            var selectedStatus = request.isAdmin
                ? EnumFilterParser.Parse<CampaignStatus>(request.status) ?? CampaignStatus.ACTIVE
                : CampaignStatus.ACTIVE;
            var version = _cache is null
                ? "uncached"
                : await _cache.GetVersionAsync(CacheScopes.Campaigns, cancellationToken);
            var key = CacheKeys.CampaignList(_lang.Code, request.isAdmin, page, pageSize,
                request.categoryId, selectedStatus.ToString(), request.search?.Trim(),
                request.sortBy, request.descending, version);
            var options = _cacheOptions?.Value ?? new CacheOptions();
            async Task<PagedList<MainInfoCampginDto>> Load(CancellationToken ct)
            {
                var paged = await _query.GetPagedAsync(new CampaignListSpecification(
                    _timeProvider, page, pageSize, _lang.IsArabic, categoryId: request.categoryId,
                    status: selectedStatus, search: request.search?.Trim(), sortBy: request.sortBy,
                    descending: request.descending), ct);
                paged.Items = paged.Items.Select(c => c.ToLanguageResult(request.isAdmin, _lang.IsArabic)).ToList();
                return paged;
            }

            var cacheOptions = new CacheEntryOptions(
                TimeSpan.FromMinutes(options.CampaignListAbsoluteMinutes),
                TimeSpan.FromMinutes(options.CampaignListSlidingMinutes));
            var result = _cache is null
                ? await Load(cancellationToken)
                : await _cache.GetOrCreateAsync(key, Load, cacheOptions, cancellationToken);

            return Result<PagedList<MainInfoCampginDto>>.Success(result);
        }
    }
}
