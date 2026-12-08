using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Common.Dtos;
using DonationHub.Infrastructure.Data;
using DonationHub.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Implementations
{
    internal class Query<TIn, TOut>(ApplicationDbContext _dbContext): IQuery<TIn, TOut> where TIn: class
                                                                                        where TOut: class
    {
        public async Task<IReadOnlyList<TOut>> GetAllAsync(Specification<TIn, TOut> spec,
            CancellationToken ct) {

            var query = _dbContext.Set<TIn>().AsNoTracking();
         
            return await QueryEvaluator.CreateQuery<TIn, TOut>(query, spec).ToListAsync(ct);
          

        }

        public async Task<PagedList<TOut>> GetPagedAsync(Specification<TIn, TOut> spec, CancellationToken ct)
        {
            var source = _dbContext.Set<TIn>().AsNoTracking();
            var filtered = QueryEvaluator.ApplyCriteria(source, spec);
            var totalCount = await filtered.CountAsync(ct);
            var items = await QueryEvaluator.CreatePagedQuery(source, spec).ToListAsync(ct);

            return new PagedList<TOut>
            {
                Items = items,
                Page = spec.Page,
                PageSize = spec.PageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)spec.PageSize)
            };
        }

        public async Task<TOut?> GetByIdAsync(Guid Id, Specification<TIn, TOut> spec, CancellationToken ct)
        {
            var query = _dbContext.Set<TIn>()
                          .AsNoTracking()
                          .Where(x => EF.Property<Guid>(x, "Id") == Id);

            return await QueryEvaluator.CreateQuery<TIn, TOut>(query, spec).FirstOrDefaultAsync(ct);
        }
    }
}
