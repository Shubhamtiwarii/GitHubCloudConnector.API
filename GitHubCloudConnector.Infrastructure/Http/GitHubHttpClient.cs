using GitHubCloudConnector.Application.DTOs;
using GitHubCloudConnector.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace GitHubCloudConnector.Infrastructure.Http
{
    public class GitHubHttpClient : IGitHubHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public GitHubHttpClient(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;

            var token = _config["GitHubSettings:Token"];

            _httpClient.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("GitHubConnector", "1.0"));

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<dynamic>> GetRepos(string username)
        {
            var res = await _httpClient.GetAsync($"users/{username}/repos");

            if (!res.IsSuccessStatusCode)
            {
                var error = await res.Content.ReadAsStringAsync();

                throw new Exception($"GitHub API Error ({res.StatusCode}): {error}");
            }
            var data = await res.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<dynamic>>(data);
        }

        public async Task CreateIssue(string owner, string repo, object request)
        {
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var res = await _httpClient.PostAsync($"repos/{owner}/{repo}/issues", content);

            if (!res.IsSuccessStatusCode)
            {
                var error = await res.Content.ReadAsStringAsync();

                throw new Exception($"GitHub API Error ({res.StatusCode}): {error}");
            }
        }
        public async Task<List<IssueDto>> GetIssues(string owner, string repo)
        {
            var res = await _httpClient.GetAsync(
                $"repos/{owner}/{repo}/issues?state=all");

            if (!res.IsSuccessStatusCode)
            {
                var error = await res.Content.ReadAsStringAsync();

                throw new Exception($"GitHub API Error ({res.StatusCode}): {error}");
            }

            var data = await res.Content.ReadAsStringAsync();

            var issues = JsonConvert.DeserializeObject<List<dynamic>>(data);

            return issues
                .Where(i => i.pull_request == null) 
                .Select(i => new IssueDto
                {
                    Title = i.title,
                    State = i.state,
                    CreatedAt = i.created_at
                })
                .ToList();
        }
    }
}
