using IssuePulse.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace IssuePulse.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
	public DbSet<Repository> Repositories => Set<Repository>();
	public DbSet<Issue> Issues => Set<Issue>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
		=> modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}