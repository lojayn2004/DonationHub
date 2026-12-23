namespace DonationHub.Application.Common.Contracts
{
    public interface IFileStoarge
    {
        Task StoreFileAsync(string fileName, byte[] file);
    }
}
