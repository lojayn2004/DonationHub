namespace DonationHub.Application.Common.Contracts
{
    public static class CacheScopes
    {
        public const string Categories = "categories";
        public const string Campaigns = "campaigns";
    }

    public static class CacheKeys
    {
        public static string Categories(string language, bool isAdmin, string version)
            => $"categories:list:{NormalizeLanguage(language)}:v={version}:page=1:size=20:cat=all:status=all:search=none:sort=none:admin={isAdmin.ToString().ToLowerInvariant()}";

        public static string CampaignList(string language, bool isAdmin, string status, string version)
            => $"campaigns:list:{NormalizeLanguage(language)}:v={version}:page=1:size=20:cat=all:status={status}:search=none:sort=none:admin={isAdmin.ToString().ToLowerInvariant()}";

        public static string SuccessStories(string language, bool isAdmin, string version)
            => $"campaigns:success-stories:{NormalizeLanguage(language)}:v={version}:page=1:size=20:cat=all:status=completed:search=none:sort=none:admin={isAdmin.ToString().ToLowerInvariant()}";

        public static string CampaignDetail(string language, bool isAdmin, Guid campaignId, string version)
            => $"campaigns:detail:{NormalizeLanguage(language)}:v={version}:{campaignId}:admin={isAdmin.ToString().ToLowerInvariant()}";

        private static string NormalizeLanguage(string language)
            => language.Equals("ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en";
    }
}
