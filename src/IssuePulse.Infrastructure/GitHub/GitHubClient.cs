using IssuePulse.Core.GitHub;
using System.Net;
using System.Net.Http.Json;

namespace IssuePulse.Infrastructure.GitHub;

internal class GitHubClient : IGitHubClient
{
	private readonly HttpClient _httpClient;

	public GitHubClient(HttpClient httpClient)
	{
		_httpClient = httpClient;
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
				return new GitHubRepositoryResult.Unavailable();
			}

			var dto = await response.Content.ReadFromJsonAsync<GitHubRepositoryDto>(cancellationToken);

			if (dto == null)
			{
				return new GitHubRepositoryResult.Unavailable();
			}

			return new GitHubRepositoryResult.Found(dto.Id, dto.Owner.Login, dto.Name, dto.Archived);
		}
		catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
		{
			return new GitHubRepositoryResult.Unavailable();
		}
		catch (HttpRequestException)
		{
			return new GitHubRepositoryResult.Unavailable();
		}
	}
}