namespace IssuePulse.Core.Auth;

public interface IAuthService
{
	public Task<RegisterResult> RegisterAsync(string email, string password, CancellationToken cancellationToken);
	public Task<LoginResult> LoginAsync(string email, string password, CancellationToken cancellationToken);
}
