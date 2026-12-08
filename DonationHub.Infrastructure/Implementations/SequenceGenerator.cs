
using DonationHub.Application.Common.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Implementations
{
    public class SequenceGenerator (DbContext _db): ISequenceGenerator
    {
        public async Task<long> GetRecieptSequenceAsync(CancellationToken ct)
        {
            var seq = await _db.Database
                .SqlQueryRaw<long>("SELECT NEXT VALUE FOR dbo.receipt_seq AS Value")
                .SingleAsync(ct);
            return seq;
        }
    }
}
