using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Common.Helpers;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Results;
using DonationHub.Domain.Results.Errors;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace DonationHub.Application.Features.Campaigns.Commands.DeleteCampaign
{
    internal class DeleteCampaignCommandHandler(IUnitOfWork _unitOfWork, 
        IAuthorizationService _authorizationService,
        ICurrentUser _currentUser,
        ICacheService? _cache = null) : IRequestHandler<DeleteCampaignCommand, Result>
    {
        public async Task<Result> Handle(DeleteCampaignCommand request, 
        CancellationToken cancellationToken)
        {
            var campaignsRepo = _unitOfWork.GetRepository<Campaign>();

            var campaign = await campaignsRepo.GetByIdAsync(request.Id, cancellationToken);

            var authorizationResult = await _authorizationService.AuthorizeAsync(
               _currentUser.Principal, campaign, new CampaignOwnershipRequirement());

            if(!authorizationResult.Succeeded)
                return Result.Failure(CampaignErrors.NotFound);

            if (campaign == null) 
               return Result.Failure(CampaignErrors.NotFound);
            
            campaignsRepo.Delete(campaign);
            await _unitOfWork.SavaChangesAsync(cancellationToken);


            if (_cache != null)
                await _cache.InvalidateAsync(CacheScopes.Campaigns, cancellationToken);

            return Result.Success();
        }
    }
}
