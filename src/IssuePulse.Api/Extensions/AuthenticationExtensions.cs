using IssuePulse.Infrastructure.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace IssuePulse.Api.Extensions;

public static class AuthenticationExtensions
{
	public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
	{
		var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
				  ?? throw new InvalidOperationException("Jwt section is missing.");

		if (string.IsNullOrWhiteSpace(jwt.Key) || jwt.Key.Length < 32)
		{
			throw new InvalidOperationException("Jwt:Key is missing or shorter than 32 characters.");
		}

		if (string.IsNullOrWhiteSpace(jwt.Issuer))
		{
			throw new InvalidOperationException("Jwt:Issuer is missing.");
		}

		if (string.IsNullOrWhiteSpace(jwt.Audience))
		{
			throw new InvalidOperationException("Jwt:Audience is missing.");
		}

		if (jwt.AccessTokenLifetimeMinutes <= 0)
		{
			throw new InvalidOperationException("Jwt:AccessTokenLifetimeMinutes must be greater than 0.");
		}

		services
			.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
			.AddJwtBearer(o =>
			{
				o.MapInboundClaims = false;
				o.TokenValidationParameters = new TokenValidationParameters
				{
					ValidIssuer = jwt.Issuer,
					ValidAudience = jwt.Audience,
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
					ClockSkew = TimeSpan.FromSeconds(30)
				};
			});
		return services;
	}
}