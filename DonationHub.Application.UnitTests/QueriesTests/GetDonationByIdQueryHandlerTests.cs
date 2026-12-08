using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Donations.Common;
using DonationHub.Application.Features.Donations.Queries.GetDonationById;
using DonationHub.Domain.Models.Donations;
using DonationHub.Domain.Models.Shared;
using DonationHub.Domain.Results.Errors;
using FluentAssertions;
using Moq;

namespace DonationHub.Application.UnitTests.QueriesTests;

public class GetDonationByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_OwnDonation_ReturnsDonation()
    {
        var donorId = Guid.NewGuid();
        var donation = CreateDonation(donorId);
        var query = CreateQuery(donation);
        var handler = new GetDonationByIdQueryHandler(query.Object);

        var result = await handler.Handle(
            new GetDonationByIdQuery(donation.Id, donorId, IsAdmin: false),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(donation.Id);
        result.Value.DonorUserId.Should().Be(donorId);
    }

    [Fact]
    public async Task Handle_DonationBelongsToAnotherUser_ReturnsNotFound()
    {
        var donation = CreateDonation(Guid.NewGuid());
        var query = CreateQuery(donation);
        var handler = new GetDonationByIdQueryHandler(query.Object);

        var result = await handler.Handle(
            new GetDonationByIdQuery(donation.Id, Guid.NewGuid(), IsAdmin: false),
            CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(DonationErrors.NotFound);
    }

    private static Mock<IQuery<Donation, DonationListDto>> CreateQuery(Donation donation)
    {
        var query = new Mock<IQuery<Donation, DonationListDto>>();
        query.Setup(repository => repository.GetByIdAsync(
                It.IsAny<Guid>(),
                It.IsAny<Specification<Donation, DonationListDto>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((
                Guid id,
                Specification<Donation, DonationListDto> specification,
                CancellationToken cancellationToken) =>
                id == donation.Id && specification.Criteria!.Compile()(donation)
                    ? new DonationListDto
                    {
                        Id = donation.Id,
                        DonorUserId = donation.DonorUserId,
                        CampaignId = donation.CampaignId,
                        Amount = donation.Amount.Amount,
                        Status = donation.DonationStatus
                    }
                    : null);
        return query;
    }

    private static Donation CreateDonation(Guid donorId)
    {
        return Donation.Create(
            Guid.NewGuid(),
            donorId,
            new Money(25, "USD"),
            1,
            100,
            DateTimeOffset.UtcNow).Value!;
    }
}
