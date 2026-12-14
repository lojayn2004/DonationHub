using DonationHub.Application.Common.Contracts;
using Hangfire;
using System.Linq.Expressions;

namespace DonationHub.Infrastructure.Implementations
{
    internal class HangfireBackgroundService(IBackgroundJobClient _client) :
        IBackgroundJobService
    {
        public string Enqueue<T>(Expression<Func<T, Task>> job)
        {
            return _client.Enqueue(job);
        }
    }
}
