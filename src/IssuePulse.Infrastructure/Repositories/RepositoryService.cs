using IssuePulse.Core.GitHub;
using IssuePulse.Core.Models;
using IssuePulse.Core.Models.Enums;
using IssuePulse.Core.Repositories;
using IssuePulse.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IssuePulse.Infrastructure.Repositories;

internal class RepositoryService : IRepositoryService
{
	private readonly AppDbContext _appDbContext;
	private readonly IGitHubClient _gitHubClient;
	private readonly TimeProvider _timeProvider;

	public RepositoryService(AppDbContext appDbContext, IGitHubClient gitHubClient, TimeProvider timeProvider)
	{
		_appDbContext = appDbContext;
		_gitHubClient = gitHubClient;
		_timeProvider = timeProvider;
	}

	public async Task<AddRepositoryResult> AddRepositoryAsync(Guid userId, string owner, string name, CancellationToken cancellationToken)
	{
		var gitHubRepositoryResult = await _gitHubClient.GetRepositoryAsync(owner, name, cancellationToken);

		if (gitHubRepositoryResult is not GitHubRepositoryResult.Found found)
		{
			return gitHubRepositoryResult switch
			{
				GitHubRepositoryResult.NotFound => new AddRepositoryResult.NotFoundOnGitHub(),
				GitHubRepositoryResult.Unavailable => new AddRepositoryResult.GitHubUnavailable(),
				_ => throw new InvalidOperationException("Unexpected GitHub repository result.")
			};
		}

		var repository = await GetOrCreateRepositoryAsync(found, cancellationToken);
		var linkAdded = await TryAddLinkAsync(userId, repository.Id, cancellationToken);

		return linkAdded
			? new AddRepositoryResult.Success(repository.Id, repository.Owner, repository.Name, repository.SyncStatus)
			: new AddRepositoryResult.AlreadyTracked();
	}

	private async Task<bool> TryAddLinkAsync(Guid userId, Guid repositoryId, CancellationToken cancellationToken)
	{
		var alreadyLinked = await _appDbContext.UserRepositories
			.AnyAsync(ur => ur.UserId == userId && ur.RepositoryId == repositoryId, cancellationToken);

		if (alreadyLinked)
		{
			return false;
		}

		_appDbContext.UserRepositories.Add(new UserRepository
		{
			UserId = userId,
			RepositoryId = repositoryId,
			AddedAt = _timeProvider.GetUtcNow()
		});

		try
		{
			await _appDbContext.SaveChangesAsync(cancellationToken);
			return true;
		}
		catch (DbUpdateException ex) when (ex.IsUniqueViolation(ConstraintNames.UserRepositoriesPrimaryKey))
		{
			return false;
		}
	}

	private async Task<Repository> GetOrCreateRepositoryAsync(GitHubRepositoryResult.Found found, CancellationToken cancellationToken)
	{
		var existing = await FindByGitHubIdAsync(found.GitHubId, cancellationToken);

		if (existing is not null)
		{
			return existing;
		}

		var repository = new Repository
		{
			Id = Guid.CreateVersion7(),
			GitHubId = found.GitHubId,
			Owner = found.Owner,
			Name = found.Name,
			IsArchived = found.Archived,
			SyncStatus = SyncStatus.Pending
		};

		_appDbContext.Repositories.Add(repository);

		try
		{
			await _appDbContext.SaveChangesAsync(cancellationToken);
			return repository;
		}
		catch (DbUpdateException ex) when (ex.IsUniqueViolation(ConstraintNames.RepositoriesGitHubId))
		{
			// Another request created the same repository first.
			_appDbContext.ChangeTracker.Clear();

			return await FindByGitHubIdAsync(found.GitHubId, cancellationToken)
				?? throw new InvalidOperationException("Repository not found after a unique violation.");
		}
	}

	private Task<Repository?> FindByGitHubIdAsync(long gitHubId, CancellationToken cancellationToken)
	{
		return _appDbContext.Repositories.FirstOrDefaultAsync(r => r.GitHubId == gitHubId, cancellationToken);
	}
}