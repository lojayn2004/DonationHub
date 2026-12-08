using System.Linq.Expressions;
using DonationHub.Application.Common.Dtos;

namespace DonationHub.Application.Common.Contracts
{
    public abstract class Specification<TIn, Tout> where TIn : class where Tout: class 
    {
        public Expression<Func<TIn, bool>>? Criteria { get; protected init; }

        public List<Expression<Func<TIn, object>>> Includes { get; } = new();

        public Expression<Func<TIn, Tout>> Projection { get; protected set; } 

        public int Skip { get; protected set; }

        public int Take { get; protected set; }

        public bool IsPagingEnabled { get; protected set; }

        public Expression<Func<TIn, object>>? OrderByAsc { get; protected set; }

        public Expression<Func<TIn, object>>? OrderByDesc{ get; protected set; }

        public int Page { get; private set; } = 1;

        public int PageSize { get; private set; } = 20;


        protected Specification(Expression<Func<TIn, bool>>? criteria)
        {
           if(criteria is not null) 
                Criteria = criteria;
        }

        protected void AddInclude(Expression<Func<TIn, object>> include)
        {
            Includes.Add(include);
        }

        // TODO:  I FEEL i may enhance to put this in a separate class to handle paging and sorting
        protected void ApplyPaging(int pageNumber, int pageSize)
        {
            Page = Math.Max(1, pageNumber);
            if(pageSize <= 0)
                pageSize = 20;
            PageSize = Math.Min(pageSize, 50);

            Skip = (int)Math.Min((long)(Page - 1) * PageSize, int.MaxValue);
            Take = PageSize;
            IsPagingEnabled = true;
        }

        protected void ApplyOrderBy(Expression<Func<TIn, object>> orderBy, bool descending)
        {
            if (descending)
                OrderByDesc = orderBy;
            else
                OrderByAsc = orderBy;
        }


    }
    
}