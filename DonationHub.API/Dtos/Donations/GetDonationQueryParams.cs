
namespace DonationHub.API.Dtos.Donations
{
    public class GetDonationQueryParams
    {

        public int page { get; set; } = 1;

        public int pageSize { get; set; } = 20;

        public string? status { get; set; } = null;

        public Guid? campaignId { get; set; } = null;

         public Guid? donorId { get; set; } = null;

        public DateTimeOffset? from { get; set; } = null;           

        public DateTimeOffset? to { get; set; } = null;
    }
}
