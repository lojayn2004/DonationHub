using DonationHub.Application.Common.Contracts;
using DonationHub.Application.Features.Donations.Commands.AddDonataion;
using DonationHub.Application.Features.Donations.Commands.MarkDonationAsSucceeded;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Models.Donations;
using DonationHub.Domain.Models.Shared;
using DonationHub.Domain.Results;
using DonationHub.Domain.Results.Errors;
using DonationHub.Shared.Options;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Moq;

namespace DonationHub.Application.UnitTests.CommandTests;

public class DonationCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IGenericRepository<Donation>> _donations = new();
    private readonly Mock<IGenericRepository<Campaign>> _campaigns = new();

    private readonly Mock<ISequenceGenerator> _seqGenerator = new();
    private readonly FakeTimeProvider _timeProvider =
        new(new DateTimeOffset(2025, 1, 15, 10, 0, 0, TimeSpan.Zero));

    public DonationCommandHandlerTests()
    {
        _unitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Donation>())
            .Returns(_donations.Object);
        _unitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Campaign>())
            .Returns(_campaigns.Object);
        _unitOfWork.Setup(unitOfWork => unitOfWork.SavaChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<int>.Success(1));
    }

    [Fact]
    public async Task AddDonation_WhenValid_AddsPendingDonationAndSavesOnce()
    {
        //var campaign = CreateCampaign();
        //var donorId = Guid.NewGuid();
        //_campaigns.Setup(repository => repository.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>()))
        //    .ReturnsAsync(campaign);
        //Donation? addedDonation = null;
        //_donations.Setup(repository => repository.Add(It.IsAny<Donation>()))
        //    .Callback<Donation>(donation => addedDonation = donation);
        //var handler = new AddDontaionCommandHandler(
        //    _unitOfWork.Object,
        //    Options.Create(new DonationOptions { MinAmount = 1, MaxAmount = 100 }),
        //    _timeProvider);

        //var result = await handler.Handle(
        //    new AddDonationCommand(campaign.Id, donorId, 25),
        //    CancellationToken.None);

        //result.IsSuccess.Should().BeTrue();
        //result.Value!.Status.Should().Be(DonationStatus.PENDING);
        //result.Value.DonorUserId.Should().Be(donorId);
        //addedDonation.Should().NotBeNull();
        //addedDonation!.DonationStatus.Should().Be(DonationStatus.PENDING);
        //addedDonation.CreatedAt.Should().Be(_timeProvider.GetUtcNow());
        //_donations.Verify(repository => repository.Add(It.IsAny<Donation>()), Times.Once);
        //_unitOfWork.Verify(unitOfWork => unitOfWork.SavaChangesAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task MarkDonationAsSucceeded_WhenSaveHasConcurrencyConflict_ReturnsConflict()
    {
        var campaign = CreateCampaign();
        var donation = CreateDonation(campaign);
        _donations.Setup(repository => repository.GetByIdAsync(donation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(donation);
        _campaigns.Setup(repository => repository.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(campaign);
        _unitOfWork.Setup(unitOfWork => unitOfWork.SavaChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<int>.Failure(CommonErrors.ConcurrencyConflict));
        _seqGenerator.Setup(generator => generator.GetRecieptSequenceAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var handler = new MarkDonationAsSucceededCommandHandler(_unitOfWork.Object, _timeProvider, _seqGenerator.Object);

        var result = await handler.Handle(
            new MarkDonationAsSucceededCommand(donation.Id),
            CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(CommonErrors.ConcurrencyConflict);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SavaChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkDonationAsSucceeded_WhenValid_UpdatesDonationAndRaisedAmount()
    {
        var campaign = CreateCampaign();
        var donation = CreateDonation(campaign);
        _donations.Setup(repository => repository.GetByIdAsync(donation.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(donation);
        _campaigns.Setup(repository => repository.GetByIdAsync(campaign.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(campaign);
        _seqGenerator.Setup(generator => generator.GetRecieptSequenceAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var handler = new MarkDonationAsSucceededCommandHandler(_unitOfWork.Object, _timeProvider, _seqGenerator.Object);

        var result = await handler.Handle(
            new MarkDonationAsSucceededCommand(donation.Id),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        donation.DonationStatus.Should().Be(DonationStatus.SUCCEEDED);
        donation.ReceiptNumber.Should().NotBeNullOrWhiteSpace();
        donation.CompletedAt.Should().Be(_timeProvider.GetUtcNow());
        campaign.RaisedAmount.Amount.Should().Be(donation.Amount.Amount);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SavaChangesAsync(CancellationToken.None), Times.Once);
    }

    private Campaign CreateCampaign()
    {
        var now = _timeProvider.GetUtcNow();
        return Campaign.Create(
            "حملة",
            "Campaign",
            "وصف",
            "Description",
            new Money(100, "USD"),
            now.AddDays(30),
            Guid.NewGuid(),
            Guid.NewGuid(),
            now).Value!;
    }

    private Donation CreateDonation(Campaign campaign)
    {
        return Donation.Create(
            campaign.Id,
            Guid.NewGuid(),
            new Money(25, "USD"),
            1,
            100,
            _timeProvider.GetUtcNow()).Value!;
    }
}
