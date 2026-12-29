using IssuePulse.Api.Contracts.Repositories;
using IssuePulse.Api.Extensions;
using IssuePulse.Core.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace IssuePulse.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RepositoriesController : ControllerBase
{
	private readonly IRepositoryService _repositoryService;

	public RepositoriesController(IRepositoryService repositoryService)
	{
		_repositoryService = repositoryService;
	}

	[HttpPost]
	public async Task<IActionResult> AddRepository(AddRepositoryRequest request, CancellationToken cancellationToken)
	{
		var result = await _repositoryService.AddRepositoryAsync(User.GetUserId(), request.Owner, request.Name, cancellationToken);

		return result switch
		{
			AddRepositoryResult.Success s => StatusCode(StatusCodes.Status201Created, new AddRepositoryResponse(s.Id, s.Owner, s.Name, s.SyncStatus.ToString())),
			AddRepositoryResult.AlreadyTracked => Problem(statusCode: StatusCodes.Status409Conflict, title: "Repository already tracked"),
			AddRepositoryResult.NotFoundOnGitHub => Problem(statusCode: StatusCodes.Status422UnprocessableEntity, title: "Repository not found on GitHub"),
			AddRepositoryResult.GitHubUnavailable => Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "GitHub is unavailable"),
			_ => throw new UnreachableException()
		};
	}
}