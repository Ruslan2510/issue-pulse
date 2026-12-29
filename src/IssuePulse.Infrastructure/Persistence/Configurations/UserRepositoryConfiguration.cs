using IssuePulse.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssuePulse.Infrastructure.Persistence.Configurations;

public class UserRepositoryConfiguration : IEntityTypeConfiguration<UserRepository>
{
	public void Configure(EntityTypeBuilder<UserRepository> builder)
	{
		builder.HasKey(ur => new { ur.UserId, ur.RepositoryId })
			.HasName(ConstraintNames.UserRepositoriesPrimaryKey);

		builder.HasIndex(i => i.RepositoryId);

		builder.HasOne(ur => ur.User)
			.WithMany(u => u.UserRepositories)
			.HasForeignKey(ur => ur.UserId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasOne(ur => ur.Repository)
			.WithMany(r => r.UserRepositories)
			.HasForeignKey(ur => ur.RepositoryId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}