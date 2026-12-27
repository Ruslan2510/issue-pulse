namespace IssuePulse.Api.Contracts.Auth;

public record RegisterResponse(
	Guid Id,
	string Email
);