using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Campaigns.Common;
using DonationHub.Application.Features.Campaigns.Specifications;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Results;
using MediatR;
using DonationHub.Shared.Options;
using Microsoft.Extensions.Options;

namespace DonationHub.Application.Features.Campaigns.Queries.GetActiveCampaigns
{
    public class GetActiveCampaignsQueryHandler(
        IQuery<Campaign, MainInfoCampginDto> _query,
        ICurrentLanguage _lang,
        TimeProvider _timeProvider,
        ICacheService? _cache = null,
        IOptions<CacheOptions>? _cacheOptions = null)
        : IRequestHandler<GetActiveCampaignsQuery, Result<IReadOnlyList<MainInfoCampginDto>>>
    {
        public async Task<Result<IReadOnlyList<MainInfoCampginDto>>> Handle(GetActiveCampaignsQuery request, 
                                                                            CancellationToken cancellationToken)
        {

            if (_cache == null)
            {
                var campaigns = await _query.GetAllAsync(new ActiveCampaignsSpecification(true, _timeProvider), cancellationToken);
                var direct = campaigns.Select(s => s.ToLanguageResult(request.isAdmin, _lang.IsArabic)).ToList();
                return Result<IReadOnlyList<MainInfoCampginDto>>.Success(direct);
            }

            var version = await _cache.GetVersionAsync(CacheScopes.Campaigns, cancellationToken);
            var key = CacheKeys.CampaignList(_lang.Code, request.isAdmin, "active", version);
            // REFACTOR: TODOOOOO 
            var options = _cacheOptions?.Value ?? new CacheOptions();
            var result = await _cache.GetOrCreateAsync(key, async ct =>
            {
                var campaigns = await _query.GetAllAsync(new ActiveCampaignsSpecification(true, _timeProvider), ct);
                return campaigns.Select(s => s.ToLanguageResult(request.isAdmin, _lang.IsArabic)).ToList();
            }, new CacheEntryOptions(
                TimeSpan.FromMinutes(options.CampaignListAbsoluteMinutes),
                TimeSpan.FromMinutes(options.CampaignListSlidingMinutes)), cancellationToken);

            return Result<IReadOnlyList<MainInfoCampginDto>>.Success(result);
        }
    }
}
