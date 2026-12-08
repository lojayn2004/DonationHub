using FluentValidation;
using DonationHub.Shared.Localization;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Auth.Commands.CreateStaff
{
    public class CreateStaffCommandValidator : AbstractValidator<CreateStaffCommand>
    {
        public CreateStaffCommandValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .EmailAddress().WithMessage(_ => localizer["Validation.Email"].Value)
                .MaximumLength(256).WithMessage(_ => localizer["Validation.MaximumLength", 256].Value);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value);

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(250).WithMessage(_ => localizer["Validation.MaximumLength", 250].Value);

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(256).WithMessage(_ => localizer["Validation.MaximumLength", 256].Value);

            RuleFor(x => x.PrefferedLanguage)
                .MaximumLength(3).WithMessage(_ => localizer["Validation.MaximumLength", 3].Value);

            RuleFor(x => x.Role)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(256).WithMessage(_ => localizer["Validation.MaximumLength", 256].Value);
        }
    }
}
