using GitHubCloudConnector.Application.DTOs;
using GitHubCloudConnector.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubCloudConnector.Application.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly IGitHubHttpClient _client;

        public GitHubService(IGitHubHttpClient client)
        {
            _client = client;
        }

        public async Task<List<RepoDto>> GetRepositories(string username)
        {
            var repos = await _client.GetRepos(username);

            return repos.Select(r => new RepoDto
            {
                Name = r.name,
                FullName = r.full_name
            }).ToList();
        }

        public async Task<string> CreateIssue(string owner, string repo, IssueRequestDto request)
        {
            await _client.CreateIssue(owner, repo, request);
            return "Issue Created Successfully";
        }
        public async Task<List<IssueDto>> GetIssues(string owner, string repo)
        {
            return await _client.GetIssues(owner, repo);
        }
    }
}
