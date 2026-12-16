using System.Security.Claims;

namespace BirdWare.Interfaces
{
    public interface ITokenClaimsValidator
    {
        Task<bool> ValidateAsync(ClaimsPrincipal principal, CancellationToken requestAborted);
    }
}
