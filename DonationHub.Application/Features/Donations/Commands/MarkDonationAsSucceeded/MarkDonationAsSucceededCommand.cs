using DonationHub.Domain.Results;
using MediatR;

namespace DonationHub.Application.Features.Donations.Commands.MarkDonationAsSucceeded
{
    public record MarkDonationAsSucceededCommand(Guid DonationId): IRequest<Result>
    {
    }
}
