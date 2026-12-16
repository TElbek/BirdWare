using BirdWare.EF.Interfaces;
using BirdWare.Interfaces;
using System.Security.Claims;

namespace BirdWare.Security
{
    public class TokenClaimsValidator(IBrugerQuery brugerQuery) : ITokenClaimsValidator
    {
        public Task<bool> ValidateAsync(ClaimsPrincipal principal, CancellationToken requestAborted)
        {
            var subject = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(subject))
            {
                var elements = subject.Split('-');
                if (elements.Length == 2 && long.TryParse(elements[1], out var _))
                {
                    var name = elements[0];
                    var id = elements[1];

                    var found = brugerQuery.HasBrugerByIdAndName(long.Parse(id), name);
                    return Task.FromResult(found);
                }
            }
            return Task.FromResult(false);
        }
    }
}
