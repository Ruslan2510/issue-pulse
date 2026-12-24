using IssuePulse.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssuePulse.Infrastructure.Persistence.Configurations;

public class IssueConfiguration : IEntityTypeConfiguration<Issue>
{
	public void Configure(EntityTypeBuilder<Issue> builder)
	{
		builder.HasKey(i => i.Id);

		builder.Property(x => x.GitHubId)
			.HasColumnName("github_id");

		builder.HasIndex(i => i.GitHubId)
			.IsUnique();

		builder.Property(i => i.Title)
			.IsRequired()
			.HasMaxLength(256);

		builder.Property(i => i.Number)
			.IsRequired();	

		builder.Property(x => x.State)
			.HasConversion<string>()
			.HasMaxLength(20);

		builder.Property(i => i.AuthorLogin)
			.IsRequired()
			.HasMaxLength(39);

		builder.HasIndex(i => new { i.RepositoryId, i.CreatedAt });
	}
}
