namespace IssuePulse.Core.Auth;

public abstract record RegisterResult
{
	private RegisterResult() { }

	public sealed record Success(Guid UserId, string Email) : RegisterResult;
	public sealed record EmailTaken : RegisterResult;
}