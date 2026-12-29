using IssuePulse.Core.Auth;
using IssuePulse.Core.GitHub;
using IssuePulse.Core.Models;
using IssuePulse.Core.Repositories;
using IssuePulse.Infrastructure.Auth;
using IssuePulse.Infrastructure.GitHub;
using IssuePulse.Infrastructure.Persistence;
using IssuePulse.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IssuePulse.Infrastructure;

public static class DependencyInjection
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<AppDbContext>(o => o
			.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
			.UseSnakeCaseNamingConvention());

		services.AddHttpClient<IGitHubClient, GitHubClient>(client =>
		{
			client.BaseAddress = new Uri("https://api.github.com/");
			client.Timeout = TimeSpan.FromSeconds(10);
			client.DefaultRequestHeaders.UserAgent.ParseAdd("IssuePulse");
			client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
		});

		services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
		services.AddSingleton(TimeProvider.System);
		services.AddSingleton<ITokenGenerator, JwtTokenGenerator>();

		services.AddScoped<IAuthService, AuthService>();
		services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
		services.AddScoped<IRepositoryService, RepositoryService>();
		return services;
	}
}
