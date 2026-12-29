using IssuePulse.Core.GitHub;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http.Json;

namespace IssuePulse.Infrastructure.GitHub;

internal class GitHubClient : IGitHubClient
{
	private readonly HttpClient _httpClient;
	private readonly ILogger<GitHubClient> _logger;

	public GitHubClient(HttpClient httpClient, ILogger<GitHubClient> logger)
	{
		_httpClient = httpClient;
		_logger = logger;
	}

	public async Task<GitHubRepositoryResult> GetRepositoryAsync(string owner, string name, CancellationToken cancellationToken)
	{
		try
		{
			using var response = await _httpClient.GetAsync($"repos/{owner}/{name}", cancellationToken);
			
			if (response.StatusCode == HttpStatusCode.NotFound)
			{
				return new GitHubRepositoryResult.NotFound();
			}

			if (!response.IsSuccessStatusCode)
			{
				_logger.LogWarning("GitHub returned {StatusCode} for {Owner}/{Name}", (int)response.StatusCode, owner, name);
				return new GitHubRepositoryResult.Unavailable();
			}

			var dto = await response.Content.ReadFromJsonAsync<GitHubRepositoryDto>(cancellationToken);

			if (dto == null)
			{
				return new GitHubRepositoryResult.Unavailable();
			}

			return new GitHubRepositoryResult.Found(dto.Id, dto.Owner.Login, dto.Name, dto.Archived);
		}
		catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
		{
			_logger.LogWarning(ex, "GitHub request timed out for {Owner}/{Name}", owner, name);
			return new GitHubRepositoryResult.Unavailable();
		}
		catch (HttpRequestException ex)
		{
			_logger.LogWarning(ex, "GitHub request failed for {Owner}/{Name}", owner, name);
			return new GitHubRepositoryResult.Unavailable();
		}
	}
}