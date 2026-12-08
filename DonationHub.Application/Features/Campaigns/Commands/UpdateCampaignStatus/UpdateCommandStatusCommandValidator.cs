using DonationHub.Domain.Models.Campaigns;
using FluentValidation;
using DonationHub.Shared.Localization;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Campaigns.Commands.UpdateCampaignStatus
{
    public class UpdateCommandStatusCommandValidator : AbstractValidator<UpdateCampaignStatusCommand>
    {
        public UpdateCommandStatusCommandValidator(IStringLocalizer<SharedResources> localizer)
        {
            string[] allowed = Enum.GetNames(typeof(CampaignStatus));

            RuleFor(x => x.campaignId)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value);

            RuleFor(x => x.status)
                .Must(status => Enum.TryParse<CampaignStatus>(status, out var parsedStatus)
                    && Enum.IsDefined(parsedStatus))
                .WithMessage(_ => localizer["Campaign.InvalidStatus", string.Join(", ", allowed)].Value);

            RuleFor(x => x.rowVersion)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value);
        }
    }
}
