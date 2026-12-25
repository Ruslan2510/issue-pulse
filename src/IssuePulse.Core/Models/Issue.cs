using IssuePulse.Core.Models.Enums;

namespace IssuePulse.Core.Models;

public class Issue
{
	public Guid Id { get; set; }
	public long GitHubId { get; set; }
	public int Number { get; set; }
	public required string Title { get; set; }
	public string? Body { get; set; }
	public IssueState State { get; set; }
	public required string AuthorLogin { get; set; }
	public DateTimeOffset CreatedAt { get; set; }
	public DateTimeOffset UpdatedAt { get; set; }
	public DateTimeOffset? ClosedAt { get; set; }

	public Guid RepositoryId { get; set; }
	public Repository Repository { get; set; } = null!;

	public ICollection<Label> Labels { get; set; } = new List<Label>();
}