using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Shared
{
    public static class IdentityResultExtensions
    {
        public static bool IsConcurrencyFailure(this IdentityResult result) =>
            result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.ConcurrencyFailure));
    }
}
