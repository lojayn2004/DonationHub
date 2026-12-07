using DonationHub.Application.Common.Dtos;
using DonationHub.Application.Features.Donations.Common;
using DonationHub.Domain.Results;
using MediatR;

namespace DonationHub.Application.Features.Donations.Queries.GetAllDonations
{
    public record GetAllDonationsQuery(
        int Page = 1,
        int PageSize = 20,
        string? Status = null,
        Guid? CampaignId = null,
        Guid? DonorId = null,
        DateTimeOffset? From = null,
        DateTimeOffset? To = null) : IRequest<Result<PagedList<DonationListDto>>>;
}
