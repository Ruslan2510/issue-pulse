namespace IssuePulse.Core.Models;

public class Label
{
	public Guid Id { get; set; }
	public long GitHubId { get; set; }
	public required string Name { get; set; }
	public string? Description { get; set; }

	public Guid RepositoryId { get; set; }
	public Repository Repository { get; set; } = null!;

	public ICollection<Issue> Issues { get; set; } = new List<Issue>();
}