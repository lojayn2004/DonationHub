using DonationHub.Shared.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DonationHub.Infrastructure.Helpers
{
    internal static  class TokenValidationHelper
    {
        public static TokenValidationParameters GetTokenValidationParameters(JwtOptions jwtOptions)
        {
            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtOptions.Issuer,

                ValidateAudience = true,
                ValidAudience = jwtOptions.Audience,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
            };
        }
    }
}
