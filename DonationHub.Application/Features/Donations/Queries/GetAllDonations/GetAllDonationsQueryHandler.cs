using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Common.Dtos;
using DonationHub.Application.Features.Donations.Common;
using DonationHub.Application.Features.Donations.Specifications;
using DonationHub.Domain.Models.Donations;
using DonationHub.Domain.Results;
using MediatR;
using DonationHub.Application.Common.Helpers;

namespace DonationHub.Application.Features.Donations.Queries.GetAllDonations
{
    public sealed class GetAllDonationsQueryHandler(IQuery<Donation, DonationListDto> query)
        : IRequestHandler<GetAllDonationsQuery, Result<PagedList<DonationListDto>>>
    {
        public async Task<Result<PagedList<DonationListDto>>> Handle(
            GetAllDonationsQuery request,
            CancellationToken cancellationToken)
        {
            var status = EnumFilterParser.Parse<DonationStatus>(request.Status);
            var paged = await query.GetPagedAsync(new DonationsPagedSpecification(
                request.Page,
                request.PageSize,
                campaignId: request.CampaignId,
                donorId: request.DonorId,
                status: status,
                from: request.From,
                to: request.To), cancellationToken);
            return Result<PagedList<DonationListDto>>.Success(paged);
        }
    }
}
