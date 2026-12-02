using FluentValidation;

namespace DonationHub.Application.Features.Donations.Commands.AddDonataion
{
    public class AddDontaionValidation: AbstractValidator<AddDonationCommand>
    {
        public AddDontaionValidation()
        {
            RuleFor(x => x.campaignId).NotEmpty();
            RuleFor(x => x.donorUserId).NotEmpty();
            RuleFor(x => x.donationAmount).GreaterThan(0);
        }
    }
}
