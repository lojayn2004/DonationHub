

using DonationHub.Application.Common.Contracts;
using DonationHub.Infrastructure.Jobs;

namespace DonationHub.Infrastructure.Implementations
{
    internal class JobSchedular(IBackgroundJobService _backgroundJob): IJobSchedular
    {
        public void EnqueueDonationReceipt(Guid donationId)
                       => _backgroundJob.Enqueue<DonationReceiptJob>(j => j.SendAsync(donationId, CancellationToken.None));
    }
}
