namespace IssuePulse.Core.GitHub;

public abstract record GitHubRepositoryResult
{
	private GitHubRepositoryResult() { }

	public sealed record Found(long GitHubId, string Owner, string Name, bool Archived) : GitHubRepositoryResult;
	public sealed record Unavailable : GitHubRepositoryResult;
	public sealed record NotFound : GitHubRepositoryResult;
}