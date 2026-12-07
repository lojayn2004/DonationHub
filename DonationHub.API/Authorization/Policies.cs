namespace DonationHub.API.Authorization
{
    public static class Policies
    {
        // role only (Admin + CampaignManager)
        public const string CanManageCampaigns = nameof(CanManageCampaigns); 

        // role + owner 
        public const string CampaignOwner = nameof(CampaignOwner);     
    }
}
