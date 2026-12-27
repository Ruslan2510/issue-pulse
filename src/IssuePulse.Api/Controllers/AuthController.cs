using IssuePulse.Api.Contracts.Auth;
using IssuePulse.Core.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace IssuePulse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
	private readonly IAuthService _authService;

	public AuthController(IAuthService authService)
	{
		_authService = authService;
	}

	[HttpPost("login")]	
	public async Task<IActionResult> Login(LoginRequest loginRequest, CancellationToken cancellationToken)
	{
		var result = await _authService.LoginAsync(loginRequest.Email, loginRequest.Password, cancellationToken);
		return result switch
		{
			LoginResult.Success s => Ok(new LoginResponse(s.AccessToken, s.ExpiresIn)),
			LoginResult.InvalidCredentials => Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid email or password"),
			_ => throw new UnreachableException()
		};
	}

	[HttpPost("register")]
	public async Task<IActionResult> Register(RegisterRequest registerRequest, CancellationToken cancellationToken)
	{
		var result = await _authService.RegisterAsync(registerRequest.Email, registerRequest.Password, cancellationToken);
		return result switch
		{
			RegisterResult.Success s => StatusCode(StatusCodes.Status201Created, new RegisterResponse(s.UserId, s.Email)),
			RegisterResult.EmailTaken => Problem(statusCode: StatusCodes.Status409Conflict, title: "Email already taken"),
			_ => throw new UnreachableException()
		};
	}

	[Authorize]
	[HttpGet("me")]
	public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
	{
		var userId = User.FindFirstValue("sub") ?? throw new InvalidOperationException("User ID not found.");
		return Ok(userId);
	}
}