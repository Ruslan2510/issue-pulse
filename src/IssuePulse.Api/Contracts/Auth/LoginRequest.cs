using System.ComponentModel.DataAnnotations;

namespace IssuePulse.Api.Contracts.Auth;

public record LoginRequest(
	[Required, EmailAddress, MaxLength(254)] string Email, 
	[Required, MaxLength(128)] string Password
);