namespace IssuePulse.Core.Models;

public class User
{
	public Guid Id { get; set; }
	public required string Email { get; set; }
	public required string PasswordHash { get; set; }
	public DateTimeOffset CreatedAt { get; set; }

	public ICollection<UserRepository> UserRepositories { get; set; } = new List<UserRepository>();
}