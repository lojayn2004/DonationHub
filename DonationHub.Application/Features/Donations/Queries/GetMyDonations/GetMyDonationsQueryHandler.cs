using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Common.Dtos;
using DonationHub.Application.Features.Donations.Common;
using DonationHub.Application.Features.Donations.Specifications;
using DonationHub.Domain.Models.Donations;
using DonationHub.Domain.Results;
using MediatR;
using DonationHub.Application.Common.Helpers;

namespace DonationHub.Application.Features.Donations.Queries.GetMyDonations
{
    public sealed class GetMyDonationsQueryHandler(
        IQuery<Donation, DonationListDto> query,
        ICurrentUser currentUser)
        : IRequestHandler<GetMyDonationsQuery, Result<PagedList<DonationListDto>>>
    {
        public async Task<Result<PagedList<DonationListDto>>> Handle(
            GetMyDonationsQuery request,
            CancellationToken cancellationToken)
        {
            var status = EnumFilterParser.Parse<DonationStatus>(request.Status);
            var paged = await query.GetPagedAsync(new DonationsPagedSpecification(
                request.Page, request.PageSize, donorId: currentUser.UserId, status: status), cancellationToken);
            return Result<PagedList<DonationListDto>>.Success(paged);
        }
    }
}
