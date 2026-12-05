using FluentValidation;
using DonationHub.Shared.Localization;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Donations.Commands.AddDonataion
{
    public class AddDontaionValidation: AbstractValidator<AddDonationCommand>
    {
        public AddDontaionValidation(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.campaignId)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value);

            RuleFor(x => x.donorUserId)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value);

            RuleFor(x => x.donationAmount)
                .GreaterThan(0).WithMessage(_ => localizer["Donation.AmountMustBePositive"].Value);
        }
    }
}
