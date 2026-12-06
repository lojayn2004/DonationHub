using System.ComponentModel.DataAnnotations;

namespace DonationHub.Shared.Options
{
    public class CacheOptions
    {
        public const string SectionName = "Cache";

        [Range(1, 1440)]
        public int CategoriesAbsoluteMinutes { get; set; } = 60;

        [Range(1, 1440)]
        public int CategoriesSlidingMinutes { get; set; } = 15;

        [Range(1, 1440)]
        public int CampaignListAbsoluteMinutes { get; set; } = 10;

        [Range(1, 1440)]
        public int CampaignListSlidingMinutes { get; set; } = 2;

        [Range(1, 1440)]
        public int CampaignDetailAbsoluteMinutes { get; set; } = 30;

        [Range(1, 1440)]
        public int CampaignDetailSlidingMinutes { get; set; } = 10;

        [Range(1, 1440)]
        public int SuccessStoriesAbsoluteMinutes { get; set; } = 10;

        [Range(1, 1440)]
        public int SuccessStoriesSlidingMinutes { get; set; } = 2;
    }
}
