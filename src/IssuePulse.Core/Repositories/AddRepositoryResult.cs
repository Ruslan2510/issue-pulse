using IssuePulse.Core.Models.Enums;

namespace IssuePulse.Core.Repositories;

public abstract record AddRepositoryResult
{
	private AddRepositoryResult() { }

	public sealed record Success(Guid Id, string Owner, string Name, SyncStatus SyncStatus) : AddRepositoryResult;
	public sealed record AlreadyTracked : AddRepositoryResult;
	public sealed record NotFoundOnGitHub : AddRepositoryResult;
	public sealed record GitHubUnavailable : AddRepositoryResult;
}