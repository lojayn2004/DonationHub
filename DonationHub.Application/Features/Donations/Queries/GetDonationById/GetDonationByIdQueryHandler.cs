using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Donations.Common;
using DonationHub.Application.Features.Donations.Specifications;
using DonationHub.Domain.Models.Donations;
using DonationHub.Domain.Results;
using DonationHub.Domain.Results.Errors;
using MediatR;

namespace DonationHub.Application.Features.Donations.Queries.GetDonationById
{
    public sealed class GetDonationByIdQueryHandler(IQuery<Donation, DonationListDto> query)
        : IRequestHandler<GetDonationByIdQuery, Result<DonationListDto>>
    {
        public async Task<Result<DonationListDto>> Handle(
            GetDonationByIdQuery request,
            CancellationToken cancellationToken)
        {
            var donation = await query.GetByIdAsync(
                request.Id,
                new DonationByIdSpecification(request.DonorId, request.IsAdmin),
                cancellationToken);

            return donation is null
                ? Result<DonationListDto>.Failure(DonationErrors.NotFound)
                : Result<DonationListDto>.Success(donation);
        }
    }
}
