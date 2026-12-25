namespace IssuePulse.Core.Models;

public class UserRepository
{
	public Guid UserId { get; set; }
	public User User { get; set; } = null!;
	public Guid RepositoryId { get; set; }
	public Repository Repository { get; set; } = null!;
	public DateTimeOffset AddedAt { get; set; }
}