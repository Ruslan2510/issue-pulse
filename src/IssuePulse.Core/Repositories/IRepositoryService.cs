namespace IssuePulse.Core.Repositories;

public interface IRepositoryService
{
	Task<AddRepositoryResult> AddRepositoryAsync(Guid userId, string owner, string name, CancellationToken cancellationToken);
}