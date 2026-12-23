using DonationHub.Application.Features.Donations.Common;

namespace DonationHub.Application.Common.Contracts
{
    public interface IReceiptPdfGenerator
    {
        byte[] GenerateDonationReceipt(DonationReceiptDto donationDto);

    }
}
