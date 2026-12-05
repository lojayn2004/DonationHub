using FluentValidation;
using DonationHub.Shared.Localization;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryCommandValidator(IStringLocalizer<SharedResources> localizer)
        {

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value);

            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(200).WithMessage(_ => localizer["Validation.MaximumLength", 200].Value);

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(200).WithMessage(_ => localizer["Validation.MaximumLength", 200].Value);

            RuleFor(x => x.DescriptionAr)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(4000).WithMessage(_ => localizer["Validation.MaximumLength", 4000].Value);

            RuleFor(x => x.DescriptionEn)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(4000).WithMessage(_ => localizer["Validation.MaximumLength", 4000].Value);

        }
    }
}
