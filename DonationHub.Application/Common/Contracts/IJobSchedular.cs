namespace DonationHub.Application.Common.Contracts
{
    public interface IJobSchedular
    {
        void EnqueueDonationReceipt(Guid donationId);
    }
}
