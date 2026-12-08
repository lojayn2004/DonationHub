using DonationHub.Application.Common.Contracts;
using DonationHub.Domain.Results;
using DonationHub.Application.Features.Categories.Common;
using DonationHub.Domain.Models.Categories;
using MediatR;
using DonationHub.Domain.Results.Errors;
using DonationHub.Application.Common.Helpers;

namespace DonationHub.Application.Features.Categories.Commands.UpdateCategory
{
    internal class UpdateCategoryCommandHandler(IUnitOfWork _unitOfWork, 
        ICurrentLanguage _lang,
        TimeProvider _timeProvider,
        ICacheService? _cache = null) : IRequestHandler<UpdateCategoryCommand, Result<CategoryResponse>>
    {
        public async Task<Result<CategoryResponse>> Handle(UpdateCategoryCommand request, 
            CancellationToken cancellationToken)
        {
            var categoryRepo = _unitOfWork.GetRepository<Category>();
            var category = await categoryRepo.GetByIdAsync(request.Id, cancellationToken);
            if(category == null)
                return Result<CategoryResponse>.Failure(CategoryErrors.NotFound);

            category.Update(request.NameAr, request.NameEn, request.DescriptionAr,
                request.DescriptionEn, _timeProvider.GetUtcNow());
            categoryRepo.Update(category);
            await _unitOfWork.SavaChangesAsync(cancellationToken);
            if (_cache != null)
                await _cache.InvalidateAsync(CacheScopes.Categories, cancellationToken);
            return Result<CategoryResponse>.Success(category.ToLanguageResult(true, _lang.IsArabic));
        }
    }
}
