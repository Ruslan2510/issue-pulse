using IssuePulse.Core.Auth;
using IssuePulse.Core.Models;
using IssuePulse.Infrastructure.Auth;
using IssuePulse.Infrastructure.Persistence;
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

		services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
		services.AddSingleton(TimeProvider.System);
		services.AddSingleton<ITokenGenerator, JwtTokenGenerator>();

		services.AddScoped<IAuthService, AuthService>();
		services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
		return services;
	}
}
