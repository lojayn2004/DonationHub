using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Models.Donations;
using DonationHub.Domain.Models.Shared;
using DonationHub.Domain.Results.Errors;
using FluentAssertions;
using Microsoft.Extensions.Time.Testing;

namespace DonationHub.Domain.UnitTests
{
    public class DontaionTests
    {
        private readonly FakeTimeProvider _timeProvider =
            new(new DateTimeOffset(2025, 1, 15, 10, 0, 0, TimeSpan.Zero));

        [Fact]
        public void CreateDonation_AmountOutOfRange_ReturnsFailure()
        {
            var campaign = CreateValidCampaign();

            var result = Donation.Create(
                campaign.Id,
                Guid.NewGuid(),
                new Money(101, "USD"),
                1,
                100,
                _timeProvider.GetUtcNow());

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(DonationErrors.AmountOutOfRange);
        }

        [Fact]
        public void UpdateDonationStatus_WhenAlreadyFinal_ReturnsInvalidState()
        {
            var campaign = CreateValidCampaign();
            var donation = CreateValidDonation(campaign);

            donation.UpdateStatus(DonationStatus.SUCCEEDED, _timeProvider.GetUtcNow())
                .IsSuccess.Should().BeTrue();
            var result = donation.UpdateStatus(DonationStatus.FAILED, _timeProvider.GetUtcNow());

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(DonationErrors.InValidState);
        }

        [Fact]
        public void AddDonation_WhenCampaignIsNotActive_ReturnsNotActive()
        {
            var campaign = CreateValidCampaign();
            campaign.UpdateCampaignStatus(CampaignStatus.EXPIRED, _timeProvider.GetUtcNow());
            var donation = CreateValidDonation(campaign);
            donation.UpdateStatus(DonationStatus.SUCCEEDED, _timeProvider.GetUtcNow());

            var result = campaign.AddDonation(donation, _timeProvider.GetUtcNow());

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(CampaignErrors.NotActive);
        }

        [Fact]
        public void AddDonation_WhenCampaignEndDateHasPassed_ReturnsNotActive()
        {
            var campaign = CreateValidCampaign();
            var donation = CreateValidDonation(campaign);
            donation.UpdateStatus(DonationStatus.SUCCEEDED, _timeProvider.GetUtcNow());
            _timeProvider.Advance(TimeSpan.FromDays(30));

            var result = campaign.AddDonation(donation, _timeProvider.GetUtcNow());

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(CampaignErrors.NotActive);
        }

        private Donation CreateValidDonation(Campaign campaign)
        {
            var result = Donation.Create(
                campaign.Id,
                Guid.NewGuid(),
                new Money(50, "USD"),
                1,
                100,
                _timeProvider.GetUtcNow());

            return result.Value!;
        }

        private Campaign CreateValidCampaign()
        {
            var now = _timeProvider.GetUtcNow();
            var result = Campaign.Create(
                titleAr: "حملة تجريبية",
                titleEn: "Dummy Campaign",
                descAr: "هذا وصف تجريبي للحملة",
                descEn: "This is a dummy description for the campaign",
                goalAmount: new Money(10000, "USD"),
                endDate: now.AddDays(30),
                categoryId: Guid.NewGuid(),
                createdByUserId: Guid.NewGuid(),
                utcNow: now);

            return result.Value;
        }
    }
}
