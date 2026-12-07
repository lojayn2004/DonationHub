

namespace DonationHub.API.Dtos.Campaigns
{
    public class GetCampaigQueryParams
    {
       
        public int page { get; set; } = 1;
        public int pageSize { get; set; } = 20;
        public string? search { get; set; } = null;
        public Guid? categoryId { get; set; } = null;
        public string? status { get; set; } = null;
        public string? sortBy { get; set; } = null;
        public bool descending { get; set; } = false;
    }
}
