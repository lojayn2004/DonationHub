namespace DonationHub.API.Dtos.Donations
{
   
    public  record CreateDonationRequest
    {
        public decimal Amount { get; init; }
    }
}
