using IssuePulse.Core.Auth;
using IssuePulse.Core.Models;
using IssuePulse.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace IssuePulse.Infrastructure.Auth;

public class AuthService : IAuthService
{
	private readonly AppDbContext _dbContext;
	private readonly IPasswordHasher<User> _passwordHasher;
	private readonly ITokenGenerator _tokenGenerator;
	private readonly TimeProvider _timeProvider;

	public AuthService(
		AppDbContext dbContext, 
		IPasswordHasher<User> passwordHasher, 
		ITokenGenerator tokenGenerator, 
		TimeProvider timeProvider)
	{
		_dbContext = dbContext;
		_passwordHasher = passwordHasher;
		_tokenGenerator = tokenGenerator;
		_timeProvider = timeProvider;
	}

	public async Task<LoginResult> LoginAsync(string email, string password, CancellationToken cancellationToken)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(email);
		ArgumentException.ThrowIfNullOrWhiteSpace(password);

		var normalizedEmail = email.Trim().ToLowerInvariant();

		var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);
	
		if (user is null)
		{
			return new LoginResult.InvalidCredentials();
		}

		var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

		if (result == PasswordVerificationResult.Failed)
		{
			return new LoginResult.InvalidCredentials();
		}
		
		if (result == PasswordVerificationResult.SuccessRehashNeeded)
		{
			user.PasswordHash = _passwordHasher.HashPassword(user, password);
			await _dbContext.SaveChangesAsync(cancellationToken);
		}

		var (token, expiresIn) = _tokenGenerator.GenerateToken(user.Id);

		return new LoginResult.Success(token, expiresIn);
	}

	public async Task<RegisterResult> RegisterAsync(string email, string password, CancellationToken cancellationToken)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(email);
		ArgumentException.ThrowIfNullOrWhiteSpace(password);

		var normalizedEmail = email.Trim().ToLowerInvariant();

		var isAlreadyTaken = await _dbContext.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken);

		if (isAlreadyTaken)
		{
			return new RegisterResult.EmailTaken();
		}

		var user = new User
		{
			Id = Guid.CreateVersion7(),
			Email = normalizedEmail,
			PasswordHash = string.Empty,
			CreatedAt = _timeProvider.GetUtcNow()
		};

		user.PasswordHash = _passwordHasher.HashPassword(user, password);

		_dbContext.Users.Add(user);

		try
		{
			await _dbContext.SaveChangesAsync(cancellationToken);
		}
		catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "ix_users_email" })
		{
			return new RegisterResult.EmailTaken();
		}

		return new RegisterResult.Success(user.Id, user.Email);
	}
}
