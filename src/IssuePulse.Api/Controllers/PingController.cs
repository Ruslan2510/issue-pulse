using Microsoft.AspNetCore.Mvc;

namespace IssuePulse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PingController : ControllerBase
{
	[HttpGet]
	public ActionResult<PingResponse> Get() => new PingResponse("ok", DateTimeOffset.UtcNow);
}

public record PingResponse(string Status, DateTimeOffset ServerTimeUtc);