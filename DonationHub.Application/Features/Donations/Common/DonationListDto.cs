using System.Text.Json.Serialization;
using DonationHub.Domain.Models.Donations;

namespace DonationHub.Application.Features.Donations.Common
{
    public sealed class DonationListDto
    {
        public Guid Id { get; set; }
        public Guid CampaignId { get; set; }
        public string CampaignTitle { get; set; } = string.Empty;
        public Guid DonorUserId { get; set; }
        public decimal Amount { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public DonationStatus Status { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? CompletedAt { get; set; }
    }
}
