using IssuePulse.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssuePulse.Infrastructure.Persistence.Configurations;

public class LabelConfiguration : IEntityTypeConfiguration<Label>
{
	public void Configure(EntityTypeBuilder<Label> builder)
	{
		builder.HasKey(l => l.Id);

		builder.Property(x => x.GitHubId)
			.HasColumnName("github_id");

		builder.HasIndex(l => l.GitHubId)
			.IsUnique();

		builder.Property(l => l.Name)
			.IsRequired()
			.HasMaxLength(50);

		builder.HasIndex(l => new { l.RepositoryId, l.Name })
			.IsUnique();

		builder.HasOne(l => l.Repository)
			.WithMany(r => r.Labels)
			.HasForeignKey(l => l.RepositoryId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasMany(l => l.Issues)
		   .WithMany(i => i.Labels)
		   .UsingEntity<IssueLabel>(
			   i => i.HasOne(x => x.Issue).WithMany().HasForeignKey(x => x.IssueId),
			   l => l.HasOne(x => x.Label).WithMany().HasForeignKey(x => x.LabelId),
			   j =>
			   {
				   j.HasKey(x => new { x.LabelId, x.IssueId });
				   j.HasIndex(x => x.IssueId);
			   });
	}
}