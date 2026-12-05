
using FluentValidation;
using MediatR;
using DonationHub.Shared.Localization;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Campaigns.Commands.CreateCampaign
{
    public class CreateCampaignCommandValidator: AbstractValidator<CreateCampaignCommand>
    {
        public CreateCampaignCommandValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(c => c.goalAmount)
                .GreaterThan(0).WithMessage(_ => localizer["Campaign.GoalAmountPositive"].Value);

            RuleFor(c => c.goalCurrency)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .Length(3).WithMessage(_ => localizer["Validation.CurrencyLength"].Value);

            RuleFor(c => c.titleAr)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MinimumLength(5).WithMessage(_ => localizer["Validation.MinimumLength", 5].Value)
                .MaximumLength(200).WithMessage(_ => localizer["Validation.MaximumLength", 200].Value);

            RuleFor(c => c.titleEn)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MinimumLength(5).WithMessage(_ => localizer["Validation.MinimumLength", 5].Value)
                .MaximumLength(200).WithMessage(_ => localizer["Validation.MaximumLength", 200].Value);

            RuleFor(c => c.descAr)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MinimumLength(5).WithMessage(_ => localizer["Validation.MinimumLength", 5].Value)
                .MaximumLength(4000).WithMessage(_ => localizer["Validation.MaximumLength", 4000].Value);

            RuleFor(c => c.descEn)
                .NotEmpty().WithMessage(_ => localizer["Validation.Required"].Value)
                .MinimumLength(5).WithMessage(_ => localizer["Validation.MinimumLength", 5].Value)
                .MaximumLength(4000).WithMessage(_ => localizer["Validation.MaximumLength", 4000].Value);

            RuleFor(c => c.categoryId)
                .NotEmpty().WithMessage(_ => localizer["Validation.CategoryIdRequired"].Value);


        }
    }
}

                                    