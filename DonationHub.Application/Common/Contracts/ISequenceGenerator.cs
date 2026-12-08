

namespace DonationHub.Application.Common.Contracts
{
    public interface ISequenceGenerator
    {
        Task<long> GetRecieptSequenceAsync(CancellationToken ct);

    }
}
