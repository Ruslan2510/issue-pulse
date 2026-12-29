namespace IssuePulse.Infrastructure.GitHub;

internal record GitHubRepositoryDto(long Id, string Name, bool Archived, GitHubOwnerDto Owner);