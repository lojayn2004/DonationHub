using DonationHub.Application.Common.Dtos;

namespace DonationHub.Application.Common.Contracts
{
    public interface IQuery<TIn, Tout> where TIn : class 
        where Tout: class
    {
        Task<Tout?> GetByIdAsync(Guid Id, Specification<TIn, Tout> spec, CancellationToken ct);

        Task<IReadOnlyList<Tout>> GetAllAsync(Specification<TIn, Tout> spec, CancellationToken ct);

        Task<PagedList<Tout>> GetPagedAsync(Specification<TIn, Tout> spec, CancellationToken ct);

    }
}
