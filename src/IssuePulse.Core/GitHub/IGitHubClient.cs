namespace IssuePulse.Core.GitHub;

public interface IGitHubClient
{
	Task<GitHubRepositoryResult> GetRepositoryAsync(string owner, string name, CancellationToken cancellationToken);
}