using DonationHub.Application.Common.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Specifications
{
    internal static class QueryEvaluator
    {
        public static IQueryable<TIn> ApplyCriteria<TIn, TOut>(
            IQueryable<TIn> inputQuery,
            Specification<TIn, TOut> specification)
            where TIn : class
            where TOut : class
        {
            if (specification.Criteria is not null)
                inputQuery = inputQuery.Where(specification.Criteria);

            foreach (var include in specification.Includes)
                inputQuery = inputQuery.Include(include);

            return inputQuery;
        }

        public static IQueryable<TOut> CreateQuery<TIn, TOut>(IQueryable<TIn> inputQuery,

            Specification<TIn, TOut> specification
            ) 
            where TIn: class
            where TOut : class
        {

            inputQuery = ApplyCriteria(inputQuery, specification);

            if(specification.OrderByAsc is not null)
            {
                inputQuery = inputQuery.OrderBy(specification.OrderByAsc);
            }


            if(specification.OrderByDesc is not null)
            {
                inputQuery = inputQuery.OrderByDescending(specification.OrderByDesc);
            }

            // TODOD: IS THISSSSS NECECSARYYYYYYYYYYYYYYYYYYYY  

            if(specification.IsPagingEnabled)
            {
                inputQuery = inputQuery.Skip(specification.Skip)
                             .Take(specification.Take);
            }
            var projectedQuery = inputQuery.Select(specification.Projection);
            return projectedQuery;

        }

        public static IQueryable<TOut> CreatePagedQuery<TIn, TOut>(
            IQueryable<TIn> inputQuery,
            Specification<TIn, TOut> specification)
            where TIn : class
            where TOut : class
        {
            inputQuery = ApplyCriteria(inputQuery, specification);

            IOrderedQueryable<TIn> orderedQuery;
            if (specification.OrderByAsc is not null)
                orderedQuery = inputQuery.OrderBy(specification.OrderByAsc);
            else if (specification.OrderByDesc is not null)
                orderedQuery = inputQuery.OrderByDescending(specification.OrderByDesc);
            else
                orderedQuery = inputQuery.OrderByDescending(x => EF.Property<DateTimeOffset>(x, "CreatedAt"));

            return orderedQuery
                .ThenBy(x => EF.Property<Guid>(x, "Id"))
                .Skip(specification.Skip)
                .Take(specification.Take)
                .Select(specification.Projection);
        }
    }
}
