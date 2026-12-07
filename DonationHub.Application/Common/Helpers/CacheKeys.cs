namespace DonationHub.Application.Common.Helpers
{

    public static class CacheKeys
    {
        public static string Categories(string language, bool isAdmin, string version)
            => $"categories:list:{NormalizeLanguage(language)}:v={version}:page=1:size=20:cat=all:status=all:search=none:sort=none:admin={isAdmin.ToString().ToLowerInvariant()}";

        public static string CampaignList(string language, bool isAdmin, int page, int pageSize, Guid? categoryId, string status, string? search, string? sortBy, bool descending, string version)
            => $"campaigns:list:{NormalizeLanguage(language)}:v={version}:page={page}:size={pageSize}:cat={categoryId?.ToString() ?? "all"}:status={Uri.EscapeDataString(status)}:search={Uri.EscapeDataString(search ?? "none")}:sort={Uri.EscapeDataString(sortBy ?? "createdAt")}:{(descending ? "desc" : "asc")}:admin={isAdmin.ToString().ToLowerInvariant()}";

        public static string SuccessStories(string language, bool isAdmin, int page, int pageSize, Guid? categoryId, string? search, string? sortBy, bool descending, string version)
            => $"campaigns:success-stories:{NormalizeLanguage(language)}:v={version}:page={page}:size={pageSize}:cat={categoryId?.ToString() ?? "all"}:status=completed:search={Uri.EscapeDataString(search ?? "none")}:sort={Uri.EscapeDataString(sortBy ?? "createdAt")}:{(descending ? "desc" : "asc")}:admin={isAdmin.ToString().ToLowerInvariant()}";

        public static string CampaignDetail(string language, bool isAdmin, Guid campaignId, string version)
            => $"campaigns:detail:{NormalizeLanguage(language)}:v={version}:{campaignId}:admin={isAdmin.ToString().ToLowerInvariant()}";

        private static string NormalizeLanguage(string language)
            => language.Equals("ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en";
    }
}
