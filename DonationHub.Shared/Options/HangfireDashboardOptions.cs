
using System.ComponentModel.DataAnnotations;


namespace DonationHub.Shared.Options
{
    public class HangfireDashboardOptions
    {
        public const string SectionName = "HangfireDashboard";

        public string Username { get; init; } = default!;
        public string Password { get; init; } = default!;
    }
}
