
using System.Linq.Expressions;

namespace DonationHub.Application.Common.Contracts
{
    public interface IBackgroundJobService
    {
        string Enqueue<T>(Expression<Func<T, Task>> job);
    }
}
