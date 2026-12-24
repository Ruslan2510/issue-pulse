using IssuePulse.Core.Models.Enums;

namespace IssuePulse.Core.Models;

public class Repository
{
	public Guid Id { get; set; }
	public long GitHubId { get; set; }
	public required string Owner { get; set; }
	public required string Name { get; set; }
	public bool IsArchived { get; set; }

	public DateTimeOffset? SyncCursor { get; set; }
	public SyncStatus SyncStatus { get; set; }
	public DateTimeOffset? LastSyncAttemptAt { get; set; }
	public string? LastSyncError { get; set; }

	public ICollection<Issue> Issues { get; set; } = new List<Issue>();
}