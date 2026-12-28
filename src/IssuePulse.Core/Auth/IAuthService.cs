namespace IssuePulse.Core.Auth;

public interface IAuthService
{
	Task<RegisterResult> RegisterAsync(string email, string password, CancellationToken cancellationToken);
	Task<LoginResult> LoginAsync(string email, string password, CancellationToken cancellationToken);
}
