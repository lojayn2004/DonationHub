using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Campaigns.Common;
using DonationHub.Application.Features.Campaigns.Specifications;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Results;
using DonationHub.Domain.Results.Errors;
using MediatR;
using DonationHub.Shared.Options;
using Microsoft.Extensions.Options;
using DonationHub.Application.Common.Helpers;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCampaignById
{

    public class GetCampaignByIdQueryHandler(IQuery<Campaign, CampaignDto> _query,
        ICurrentLanguage _curLanguage,
        TimeProvider _timeProvider,
        ICacheService? _cache = null,
        IOptions<CacheOptions>? _cacheOptions = null) : IRequestHandler<GetCampaignById, Result<CampaignDto>>
    {
        public async Task<Result<CampaignDto>> Handle(GetCampaignById request, CancellationToken cancellationToken)
        {
            // if cache is not available, get the campaign directly from the database
            if (_cache == null)
            {
                var directDto = await _query.GetByIdAsync(request.id,
                    new CampaignWithCategorySpecification(_timeProvider), cancellationToken);
                if (directDto == null)
                    return Result<CampaignDto>.Failure(CampaignErrors.NotFound);
                return Result<CampaignDto>.Success(directDto.ToLanguageResult(request.isAdmin, _curLanguage.IsArabic));
            }

            // if cache is available, get the campaign from the cache

            var version = await _cache.GetVersionAsync(CacheScopes.Campaigns, cancellationToken);

            var key = CacheKeys.CampaignDetail(_curLanguage.Code, request.isAdmin, request.id, version);

            var options = _cacheOptions?.Value ?? new CacheOptions();

            var cachingOptions = new CacheEntryOptions(
                TimeSpan.FromMinutes(options.CampaignDetailAbsoluteMinutes),
                TimeSpan.FromMinutes(options.CampaignDetailSlidingMinutes));

            var campaignDto = await _cache.GetOrCreateAsync(key,
                                                GetIfNotFoundFactory(request.id, request.isAdmin), 
                                                cachingOptions, 
                                                cancellationToken);

            if (campaignDto == null)
                return Result<CampaignDto>.Failure(CampaignErrors.NotFound);

            return Result<CampaignDto>.Success(campaignDto);
        }

        private Func<CancellationToken, Task<CampaignDto?>> GetIfNotFoundFactory(Guid Id, bool isAdmin)
        {
            return async ct =>
            {
                var dto = await _query.GetByIdAsync(
                    Id,
                    new CampaignWithCategorySpecification(_timeProvider),
                    ct);

                return dto?.ToLanguageResult(isAdmin, _curLanguage.IsArabic);
            };
        }


    }

}