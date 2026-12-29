using IssuePulse.Core.GitHub;
using IssuePulse.Core.Models;
using IssuePulse.Core.Models.Enums;
using IssuePulse.Core.Repositories;
using IssuePulse.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IssuePulse.Infrastructure.Repositories;

public class RepositoryService : IRepositoryService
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

		var repository = await _appDbContext.Repositories.FirstOrDefaultAsync(r => r.GitHubId == found.GitHubId, cancellationToken);

		if (repository == null)
		{
			var newRepository = new Repository
			{
				Id = Guid.CreateVersion7(),
				GitHubId = found.GitHubId,
				Owner = found.Owner,
				IsArchived = found.Archived,
				Name = found.Name,
				SyncStatus = SyncStatus.Pending,
				SyncCursor = null,
			};

			_appDbContext.Repositories.Add(newRepository);
			repository = newRepository;
		}
		else
		{
			var isRelated = await _appDbContext.UserRepositories.AnyAsync(ur => ur.UserId == userId && ur.Repository.GitHubId == found.GitHubId, cancellationToken);

			if (isRelated)
			{
				return new AddRepositoryResult.AlreadyTracked();
			}
		}

		var userRepository = new UserRepository
		{
			UserId = userId,
			Repository = repository,
			AddedAt = _timeProvider.GetUtcNow(),
		};

		_appDbContext.UserRepositories.Add(userRepository);

		await _appDbContext.SaveChangesAsync(cancellationToken);

		return new AddRepositoryResult.Success(repository.Id, found.Owner, found.Name, repository.SyncStatus);
	}
}