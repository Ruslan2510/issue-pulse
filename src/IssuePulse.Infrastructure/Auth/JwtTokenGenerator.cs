using IssuePulse.Core.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace IssuePulse.Infrastructure.Auth;

public class JwtTokenGenerator : ITokenGenerator
{
	private readonly JwtOptions _options;
	private readonly TimeProvider _timeProvider;

	public JwtTokenGenerator(IOptions<JwtOptions> options, TimeProvider timeProvider)
	{
		_options = options.Value;
		_timeProvider = timeProvider;
	}

	public (string Token, int ExpiresIn) GenerateToken(Guid userId)
	{
		var now = _timeProvider.GetUtcNow();
		var lifetime = TimeSpan.FromMinutes(_options.AccessTokenLifetimeMinutes);
		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));

		var descriptor = new SecurityTokenDescriptor
		{
			Issuer = _options.Issuer,
			Audience = _options.Audience,
			Subject = new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, userId.ToString())]),
			IssuedAt = now.UtcDateTime,
			NotBefore = now.UtcDateTime,
			Expires = (now + lifetime).UtcDateTime,
			SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
		};

		var token = new JsonWebTokenHandler().CreateToken(descriptor);
		return (token, (int)lifetime.TotalSeconds);
	}
}