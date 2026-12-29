using System.Security.Claims;

namespace IssuePulse.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
	public static Guid GetUserId(this ClaimsPrincipal user)
	{
		var value = user.FindFirstValue("sub")
			?? throw new InvalidOperationException("Claim 'sub' is missing.");

		return Guid.Parse(value);
	}
}