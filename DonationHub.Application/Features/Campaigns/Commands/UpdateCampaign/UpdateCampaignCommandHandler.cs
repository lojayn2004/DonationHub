using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Common.Helpers;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Results;
using DonationHub.Domain.Results.Errors;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace DonationHub.Application.Features.Campaigns.Commands.UpdateCampaign
{

    public class UpdateCampaignHandler(IUnitOfWork _unitOfWork, 
                                      TimeProvider _timeProvider, 
                                      IConcurrencyHandler<Campaign> _concurrencyHandler,
                                      IAuthorizationService _authorizationService,
                                      ICurrentUser _currentUser,
                                      ICacheService? _cache = null) :
        IRequestHandler<UpdateCampaignCommand, Result>
    {
        public async Task<Result> Handle(UpdateCampaignCommand request, 
            CancellationToken cancellationToken)
        {
            var campaignRepo = _unitOfWork.GetRepository<Campaign>();

            var campaign = await campaignRepo.GetByIdAsync(request.campaignId, cancellationToken);

            if (campaign == null)
                return Result.Failure(CampaignErrors.NotFound);

            var authorizationResult = await _authorizationService.AuthorizeAsync(
              _currentUser.Principal, campaign, new CampaignOwnershipRequirement());

            if (!authorizationResult.Succeeded)
                return Result.Failure(CampaignErrors.NotFound);

            Result updateResult = campaign.Update(request.titleAr, request.titleEn, request.descAr, request.descEn,
                request.goalAmount, request.endDate, request.categoryId, _timeProvider.GetUtcNow());


            if (!updateResult.IsSuccess)
                return Result.Failure(updateResult.Error);

            campaignRepo.Update(campaign);
            _concurrencyHandler.HandleConcurrentUpdate(campaign, request.rowVersion);



            var result = await _unitOfWork.SavaChangesAsync(cancellationToken);

            if (!result.IsSuccess)
            {
                if (result.Error.Type == ErrorType.Conflict)
                    return Result.Failure(CampaignErrors.ConcurrencyConflict);
                return Result.Failure(result.Error);
            }

            if (_cache != null)
                await _cache.InvalidateAsync(CacheScopes.Campaigns, cancellationToken);
            return Result.Success();
        }
    }
}