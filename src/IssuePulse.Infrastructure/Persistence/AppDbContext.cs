using IssuePulse.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace IssuePulse.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
	public DbSet<Repository> Repositories => Set<Repository>();
	public DbSet<UserRepository> UserRepositories => Set<UserRepository>();
	public DbSet<User> Users => Set<User>();

	public DbSet<Issue> Issues => Set<Issue>();
	public DbSet<IssueLabel> IssueLabels => Set<IssueLabel>();
	public DbSet<Label> Labels => Set<Label>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
		=> modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}