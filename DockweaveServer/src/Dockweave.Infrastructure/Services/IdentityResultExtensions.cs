using Dockweave.Application.Common.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace Dockweave.Infrastructure.Services;

public static class IdentityResultExtensions
{
    public static void ThrowIfFailed(this IdentityResult result)
    {
        if (result.Succeeded)
        {
            return;
        }

        var codes = result.Errors.Select(e => e.Code).Distinct().ToArray();
        throw new IdentityOperationException(new Dictionary<string, string[]> { ["identity"] = codes });
    }
}
