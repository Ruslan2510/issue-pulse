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