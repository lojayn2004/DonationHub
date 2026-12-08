using System.ComponentModel.DataAnnotations;

namespace DonationHub.Shared.Options;

public sealed class RateLimitOptions
{
    public const string SectionName = "RateLimitOptions";

    [Range(1, int.MaxValue)]
    public int GlobalRequestsPerMinute { get; set; } = 100;

    [Range(1, int.MaxValue)]
    public int AuthRequestsPerMinute { get; set; } = 10;

    [Range(1, int.MaxValue)]
    public int DonationsRequestsPerMinute { get; set; } = 20;
}
