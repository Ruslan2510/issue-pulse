using IssuePulse.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssuePulse.Infrastructure.Persistence.Configurations;

public class RepositoryConfiguration : IEntityTypeConfiguration<Repository>
{
	public void Configure(EntityTypeBuilder<Repository> builder)
	{
		builder.HasKey(r => r.Id);

		builder.Property(x => x.GitHubId)
			.HasColumnName("github_id");

		builder.HasIndex(r => r.GitHubId)
			.IsUnique()
			.HasDatabaseName(ConstraintNames.RepositoriesGitHubId); ;

		builder.Property(r => r.Name)
			.IsRequired()
			.HasMaxLength(100);

		builder.Property(r => r.Owner)
			.IsRequired()
			.HasMaxLength(39);

		builder.Property(r => r.IsArchived)
			.IsRequired();

		builder.Property(x => x.SyncStatus)
			.HasConversion<string>()
			.HasMaxLength(20);

		builder.HasIndex(r => new { r.Owner, r.Name })
			.IsUnique();

		builder.HasMany(r => r.Issues)
			.WithOne(i => i.Repository)
			.HasForeignKey(i => i.RepositoryId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}