namespace IssuePulse.Api.Contracts.Repositories;

public record AddRepositoryResponse(Guid Id, string Owner, string Name, string SyncStatus);
