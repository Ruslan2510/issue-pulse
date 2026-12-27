namespace IssuePulse.Core.Auth;

public abstract record RegisterResult
{
	private RegisterResult() { }   // наследники только внутри этого типа

	public sealed record Success(Guid UserId, string Email) : RegisterResult;
	public sealed record EmailTaken : RegisterResult;
}