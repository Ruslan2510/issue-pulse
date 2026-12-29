using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace IssuePulse.Infrastructure.Persistence;

internal static class DbUpdateExceptionExtensions
{
	public static bool IsUniqueViolation(this DbUpdateException exception, string constraintName)
	{
		return exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } postgresException
			&& postgresException.ConstraintName == constraintName;
	}
}