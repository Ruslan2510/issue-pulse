namespace IssuePulse.Core.Auth;

public interface ITokenGenerator
{
	(string Token, int ExpiresIn) GenerateToken(Guid userId);
}