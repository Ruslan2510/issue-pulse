using IssuePulse.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssuePulse.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		builder.HasKey(u => u.Id);

		builder.Property(u => u.Email)
			.IsRequired()
			.HasMaxLength(254);

		builder.HasIndex(u => u.Email)
			.IsUnique()
			.HasDatabaseName(ConstraintNames.UsersEmail);

		builder.Property(u => u.PasswordHash)
			.IsRequired()
			.HasMaxLength(256);
	}
}