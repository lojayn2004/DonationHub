using DonationHub.Application.Features.Donations.Common;
using DonationHub.Domain.Results;
using MediatR;

namespace DonationHub.Application.Features.Donations.Queries.GetDonationById
{
    public sealed record GetDonationByIdQuery(Guid Id, Guid DonorId, bool IsAdmin)
        : IRequest<Result<DonationListDto>>;
}
