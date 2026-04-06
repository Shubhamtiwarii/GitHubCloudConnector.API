using GitHubCloudConnector.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubCloudConnector.Application.Interfaces
{
    public interface IGitHubHttpClient
    {
        Task<List<dynamic>> GetRepos(string username);
        Task CreateIssue(string owner, string repo, object request);
        Task<List<IssueDto>> GetIssues(string owner, string repo);
    }
}
