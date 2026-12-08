using DonationHub.Application.Common.Dtos;
using DonationHub.Application.Features.Donations.Common;
using DonationHub.Domain.Results;
using MediatR;

namespace DonationHub.Application.Features.Donations.Queries.GetMyDonations
{
    public record GetMyDonationsQuery(

        int Page = 1,
        int PageSize = 20,
        string? Status = null) : IRequest<Result<PagedList<DonationListDto>>>;
}
