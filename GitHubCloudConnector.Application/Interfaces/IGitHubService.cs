using GitHubCloudConnector.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubCloudConnector.Application.Interfaces
{
    public interface IGitHubService
    {
        Task<List<RepoDto>> GetRepositories(string username);
        Task<string> CreateIssue(string owner, string repo, IssueRequestDto request);

        Task<List<IssueDto>> GetIssues(string owner, string repo);
    }
}
