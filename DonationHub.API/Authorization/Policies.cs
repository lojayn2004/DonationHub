namespace DonationHub.API.Authorization
{
    public static class Policies
    {
        public const string CanManageCampaigns = nameof(CanManageCampaigns); // role only
        public const string CampaignOwner = nameof(CampaignOwner);      // role + owner 
    }
}
