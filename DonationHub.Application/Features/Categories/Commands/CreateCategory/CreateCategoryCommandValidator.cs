using FluentValidation;
using DonationHub.Shared.Localization;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(100).WithMessage(_ => localizer["Validation.MaximumLength", 100].Value);

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(100).WithMessage(_ => localizer["Validation.MaximumLength", 100].Value);

            RuleFor(x => x.DescriptionAr)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(4000).WithMessage(_ => localizer["Validation.MaximumLength", 4000].Value);

            RuleFor(x => x.DescriptionEn)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MaximumLength(4000).WithMessage(_ => localizer["Validation.MaximumLength", 4000].Value);
        }
    }
  
}
