

using System.Security.Claims;

namespace DonationHub.Application.Common.Contracts
{
    public interface ICurrentUser
    {
        ////string? Id { get; }
        //bool IsAdmin { get; }

        ClaimsPrincipal Principal { get; }
        Guid UserId { get; }
    }

}
