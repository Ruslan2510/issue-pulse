namespace IssuePulse.Core.Auth;

public abstract record LoginResult
{
	private LoginResult() { }

	public sealed record Success(string AccessToken, int ExpiresIn) : LoginResult;
	public sealed record InvalidCredentials : LoginResult;
}