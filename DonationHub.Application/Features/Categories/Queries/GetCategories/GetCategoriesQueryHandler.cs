using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Categories.Common;
using DonationHub.Application.Features.Categories.Specifications;
using DonationHub.Domain.Models.Categories;
using DonationHub.Domain.Results;
using MediatR;
using DonationHub.Shared.Options;
using Microsoft.Extensions.Options;
using DonationHub.Application.Common.Helpers;


namespace DonationHub.Application.Features.Categories.Queries.GetCategories
{
    internal class GetCategoriesQueryHandler(IQuery<Category, Category> _query,
        ICurrentLanguage _lang,
        ICacheService? _cache = null,
        IOptions<CacheOptions>? _cacheOptions = null): IRequestHandler<GetCategoriesQuery, Result<IReadOnlyList<CategoryResponse>>>
    {
        public async Task<Result<IReadOnlyList<CategoryResponse>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {


            if (_cache == null)
            {
                var categories = await _query.GetAllAsync(new CategorySpecification(), cancellationToken);
                var direct = categories.Select(c => c.ToLanguageResult(request.isAdmin, _lang.IsArabic)).ToList();
                return Result<IReadOnlyList<CategoryResponse>>.Success(direct);
            }

            var version = await _cache.GetVersionAsync(CacheScopes.Categories, cancellationToken);
            var key = CacheKeys.Categories(_lang.Code, request.isAdmin, version);
            var options = _cacheOptions?.Value ?? new CacheOptions();
            var result = await _cache.GetOrCreateAsync(key, async ct =>
            {
                var categories = await _query.GetAllAsync(new CategorySpecification(), ct);
                return categories.Select(c => c.ToLanguageResult(request.isAdmin, _lang.IsArabic)).ToList();
            }, new CacheEntryOptions(
                TimeSpan.FromMinutes(options.CategoriesAbsoluteMinutes),
                TimeSpan.FromMinutes(options.CategoriesSlidingMinutes)), cancellationToken);

            return Result<IReadOnlyList<CategoryResponse>>.Success(result);
        }
    }
}
