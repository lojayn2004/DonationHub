
using DonationHub.Application.Common.Contracts;
using System.Security.Claims;

namespace DonationHub.API.Authorization
{
    public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
    {
        public ClaimsPrincipal Principal => accessor.HttpContext!.User;
        public Guid UserId => Guid.Parse(
            Principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? Principal.FindFirstValue("sub")!);
    }
}
