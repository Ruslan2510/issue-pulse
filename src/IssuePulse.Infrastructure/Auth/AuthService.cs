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

	public AuthService(AppDbContext dbContext, IPasswordHasher<User> passwordHasher)
	{
		_dbContext = dbContext;
		_passwordHasher = passwordHasher;
	}

	public Task<LoginResult> LoginAsync(string email, string password, CancellationToken cancellationToken)
	{
		throw new NotImplementedException();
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
			CreatedAt = DateTimeOffset.UtcNow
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
