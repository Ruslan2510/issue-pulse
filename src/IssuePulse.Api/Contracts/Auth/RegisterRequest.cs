using System.ComponentModel.DataAnnotations;

namespace IssuePulse.Api.Contracts.Auth;

public record RegisterRequest(
	[Required, 
		RegularExpression(@"\s*[^@\s\p{Cc}]+@[^@\s\p{Cc}]+\s*", ErrorMessage = "Invalid email."),
		MaxLength(254)] string Email,
	[Required, MinLength(8), MaxLength(128)] string Password
);