using FluentValidation;
using DonationHub.Shared.Localization;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Auth.Commands.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .EmailAddress().WithMessage(_ => localizer["Validation.Email"].Value)
                .MaximumLength(256).WithMessage(_ => localizer["Validation.MaximumLength", 256].Value);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value);
        }
    }
}
