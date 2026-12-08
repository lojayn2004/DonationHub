using DonationHub.Application.Common.Helpers;
using DonationHub.Application.Features.Campaigns.Specifications;
using DonationHub.Domain.Models.Campaigns;
using DonationHub.Domain.Models.Shared;

namespace DonationHub.Application.UnitTests
{
    public class CampaignListSpecificationTests
    {
        //[Fact]
        //public void Specification_ClampsPagingAndUsesWhitelistedSort()
        //{
        //    var specification = new CampaignListSpecification(
        //        TimeProvider.System,
        //        page: 2,
        //        pageSize: 100,
        //        isArabic: false,
        //        sortBy: "endDate",
        //        descending: false);

        //    Assert.Equal(2, specification.Page);
        //    Assert.Equal(50, specification.PageSize);
        //    Assert.Equal(50, specification.Skip);
        //    Assert.Equal(50, specification.Take);
        //    Assert.NotNull(specification.OrderByAsc);
        //    Assert.Null(specification.OrderByDesc);
        //}

        [Fact]
        public void Specification_IgnoresNonWhitelistedSortValues()
        {
            var specification = new CampaignListSpecification(
                TimeProvider.System, 1, 20, isArabic: false, sortBy: "TitleEn");

            Assert.Null(specification.OrderByAsc);
            Assert.Null(specification.OrderByDesc);
        }

        [Theory]
        [InlineData("ACTIVE", CampaignStatus.ACTIVE)]
        [InlineData("completed", CampaignStatus.COMPLETED)]
        public void EnumFilterParser_AcceptsNamedCampaignStatuses(string value, CampaignStatus expected)
        {
            Assert.Equal(expected, EnumFilterParser.Parse<CampaignStatus>(value));
        }

        [Fact]
        public void EnumFilterParser_RejectsNumericAndUnknownValues()
        {
            Assert.Null(EnumFilterParser.Parse<CampaignStatus>("1"));
            Assert.Null(EnumFilterParser.Parse<CampaignStatus>("unknown"));
        }

        [Fact]
        public void Specification_SearchesOnlyTheCurrentLanguageTitle()
        {
            var now = DateTimeOffset.UtcNow;
            var categoryId = Guid.NewGuid();
            var ownerId = Guid.NewGuid();
            var campaign = Campaign.Create(
                "حملة إغاثة",
                "Relief campaign",
                "وصف",
                "Description",
                new Money(100, "EGP"),
                now.AddDays(10),
                categoryId,
                ownerId,
                now).Value!;

            var arabic = new CampaignListSpecification(
                TimeProvider.System, 1, 20, isArabic: true, search: "إغاثة");
            var english = new CampaignListSpecification(
                TimeProvider.System, 1, 20, isArabic: false, search: "Relief");
            var wrongLanguage = new CampaignListSpecification(
                TimeProvider.System, 1, 20, isArabic: false, search: "إغاثة");

            Assert.True(arabic.Criteria!.Compile()(campaign));
            Assert.True(english.Criteria!.Compile()(campaign));
            Assert.False(wrongLanguage.Criteria!.Compile()(campaign));
        }
    }
}
