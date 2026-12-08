
using DonationHub.Application.Common.Contracts;
using DonationHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DonationHub.Infrastructure.Implementations
{
    public class SequenceGenerator (ApplicationDbContext _db): ISequenceGenerator
    {
        public async Task<long> GetRecieptSequenceAsync(CancellationToken ct)
        {
            var conn = _db.Database.GetDbConnection();

            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(ct);

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT NEXT VALUE FOR dbo.receipt_seq";
            cmd.CommandType = CommandType.Text;

            var result = await cmd.ExecuteScalarAsync(ct);
            return Convert.ToInt64(result);
        }
    }
}
