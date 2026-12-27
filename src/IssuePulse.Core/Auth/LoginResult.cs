namespace IssuePulse.Core.Auth;

public abstract record LoginResult
{
	private LoginResult() { }   // наследники только внутри этого типа

	public sealed record Success(string AccessToken, int ExpiresIn) : LoginResult;
	public sealed record InvalidCredentials : LoginResult;
}