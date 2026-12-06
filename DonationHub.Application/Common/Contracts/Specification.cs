using System.Linq.Expressions;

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



        protected Specification(Expression<Func<TIn, bool>>? criteria)
        {
           if(criteria is not null) 
                Criteria = criteria;
        }

        protected void AddInclude(Expression<Func<TIn, object>> include)
        {
            Includes.Add(include);
        }

        protected void ApplyPaging(int pageNumber, int pageSize)
        {
            Skip = (pageNumber - 1) * pageSize;
            Take = pageSize;
            IsPagingEnabled = true;
        }

        


    }
    
}