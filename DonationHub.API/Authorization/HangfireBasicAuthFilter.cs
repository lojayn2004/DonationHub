using DonationHub.Shared.Options;
using Hangfire.Annotations;
using Hangfire.Dashboard;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace DonationHub.API.Authorization
{
    public class HangfireBasicAuthFilter(HangfireDashboardOptions _opts): IDashboardAuthorizationFilter
    {
        public bool Authorize([NotNull] DashboardContext context)
        {
            var http = context.GetHttpContext();
            var header = http.Request.Headers.Authorization.ToString();

            if (header.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(header["Basic ".Length..]));
                    var sep = decoded.IndexOf(':');
                    if (sep > 0)
                    {
                        var user = decoded[..sep];
                        var pass = decoded[(sep + 1)..];

                        // constant-time comparison
                        var userOk = CryptographicOperations.FixedTimeEquals(
                            Encoding.UTF8.GetBytes(user), Encoding.UTF8.GetBytes(_opts.Username));
                        var passOk = CryptographicOperations.FixedTimeEquals(
                            Encoding.UTF8.GetBytes(pass), Encoding.UTF8.GetBytes(_opts.Password));

                        if (userOk && passOk) return true;
                    }
                }
                catch (FormatException) {  }

            }
            http.Response.Headers.WWWAuthenticate = "Basic realm=\"Hangfire Dashboard\"";
            return false; 
        }
    }
}
