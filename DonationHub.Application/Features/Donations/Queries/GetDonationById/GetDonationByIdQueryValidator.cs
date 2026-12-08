using DonationHub.Shared.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Donations.Queries.GetDonationById
{
    public class GetDonationByIdQueryValidator: AbstractValidator<GetDonationByIdQuery>
    {
        public GetDonationByIdQueryValidator(IStringLocalizer<SharedResources> _localizer)
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_ => _localizer["Validation.Required"].Value);
        }
    }
    
}
