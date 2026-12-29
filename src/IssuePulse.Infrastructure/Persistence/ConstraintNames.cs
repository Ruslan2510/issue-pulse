namespace IssuePulse.Infrastructure.Persistence;

internal static class ConstraintNames
{
	public const string UsersEmail = "ix_users_email";
	public const string RepositoriesGitHubId = "ix_repositories_github_id";
	public const string UserRepositoriesPrimaryKey = "pk_user_repositories";
}