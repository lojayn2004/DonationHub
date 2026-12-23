
namespace DonationHub.Application.Features.Donations.Common
{
    public class DonationReceiptDto
    {
        public string CampaignTitle { get; set; } = default!;

        public string Category { get; set; } = default!;

        public string ReceiptNumber { get; set; } = default!;


        public DateTimeOffset TransactionDate { get; set; }

        public string? DonorName { get; set; } // null if ananymous

        public decimal Amount { get; set; }


        public string Currency { get; set; } = default!;

        public string PrefferredLanguage { get; set; } = default!;

    }
}
