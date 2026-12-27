using IssuePulse.Api.Contracts.Auth;
using IssuePulse.Core.Auth;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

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

	[HttpPost("register")]
	public async Task<IActionResult> Register(RegisterRequest registerRequest, CancellationToken cancellationToken)
	{
		var result = await _authService.RegisterAsync(registerRequest.Email, registerRequest.Password, cancellationToken);
		return result switch
		{
			RegisterResult.Success s => StatusCode(StatusCodes.Status201Created, new RegisterResponse(s.UserId, s.Email)),
			RegisterResult.EmailTaken => Problem(statusCode: StatusCodes.Status409Conflict, title: "Email Already Taken"),
			_ => throw new UnreachableException()
		};
	}
}