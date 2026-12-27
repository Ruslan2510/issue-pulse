using System.ComponentModel.DataAnnotations;

namespace IssuePulse.Api.Contracts.Auth;

public record RegisterRequest(
	[Required, EmailAddress, MaxLength(254)] string Email,
	[Required, MinLength(8), MaxLength(128)] string Password
);