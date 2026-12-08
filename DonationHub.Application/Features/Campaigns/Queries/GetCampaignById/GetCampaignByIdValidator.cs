using DonationHub.Shared.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Campaigns.Queries.GetCampaignById
{
    public class GetCampaignByIdValidator: AbstractValidator<GetCampaignById>
    {
        public GetCampaignByIdValidator(IStringLocalizer<SharedResources> _localizer)
        {
            RuleFor(x => x.id)
                .NotEmpty().WithMessage(_ => _localizer["Validation.Required"].Value);
        }
    }
}