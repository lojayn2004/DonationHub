using DonationHub.Application.Common.Contracts;
using DonationHub.Domain.Results;
using DonationHub.Domain.Models.Categories;
using MediatR;
using DonationHub.Domain.Results.Errors;
using DonationHub.Application.Features.Categories.Specifications;
using DonationHub.Application.Common.Helpers;

namespace DonationHub.Application.Features.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryCommandHandler(IUnitOfWork _unitOfWork,
        ICacheService? _cache = null): IRequestHandler<DeleteCategoryCommand, Result>
    {
        public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var categoryRepo = _unitOfWork.GetRepository<Category>();
            var category = await categoryRepo.GetByIdAsync(
                request.Id,
                new CategoryWithCampaignsSpecification(),
                cancellationToken);
            if (category == null)
                return Result.Failure(CategoryErrors.NotFound);

            if (!category.CanBeDeleted())
                return Result.Failure(CategoryErrors.Conflict);

            categoryRepo.Delete(category);
            await _unitOfWork.SavaChangesAsync(cancellationToken);
            if (_cache != null)
                await _cache.InvalidateAsync(CacheScopes.Categories, cancellationToken);
            return Result.Success();
        }
    }
}
