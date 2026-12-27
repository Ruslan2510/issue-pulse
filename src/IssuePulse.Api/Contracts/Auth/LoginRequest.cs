using System.ComponentModel.DataAnnotations;

namespace IssuePulse.Api.Contracts.Auth;

public record LoginRequest(
	[Required, EmailAddress] string Email, 
	[Required] string Password
);