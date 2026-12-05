using FluentValidation;
using DonationHub.Shared.Localization;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Auth.Commands.Register
{
    public class RegisterDonerCommandValidator : AbstractValidator<RegisterDonerCommand>
    {
        public RegisterDonerCommandValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .EmailAddress().WithMessage(_ => localizer["Validation.Email"].Value)
                .MaximumLength(256).WithMessage(_ => localizer["Validation.MaximumLength", 256].Value);

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(250).WithMessage(_ => localizer["Validation.MaximumLength", 250].Value);

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(256).WithMessage(_ => localizer["Validation.MaximumLength", 256].Value);

            RuleFor(x => x.PrefferedLanguage)
                .MaximumLength(3).WithMessage(_ => localizer["Validation.MaximumLength", 3].Value);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(_ => localizer["Auth.PasswordRequired"].Value)
                .MinimumLength(8).WithMessage(_ => localizer["Auth.PasswordMinimumLength", 8].Value)
                .Matches("[A-Z]").WithMessage(_ => localizer["Auth.PasswordUppercaseRequired"].Value)
                .Matches("[a-z]").WithMessage(_ => localizer["Auth.PasswordLowercaseRequired"].Value)
                .Matches("[0-9]").WithMessage(_ => localizer["Auth.PasswordDigitRequired"].Value);
        }
    }
}
