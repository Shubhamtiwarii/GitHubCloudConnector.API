using GitHubCloudConnector.Application.DTOs;
using GitHubCloudConnector.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GitHubCloudConnector.API.Controllers
{
    [ApiController]
    [Route("api/github")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _service;

        public GitHubController(IGitHubService service)
        {
            _service = service;
        }

        [HttpGet("repos/{username}")]
        public async Task<IActionResult> GetRepos(string username)
        {
            return Ok(await _service.GetRepositories(username));
        }

        [HttpPost("create-issue")]
        public async Task<IActionResult> CreateIssue(string owner, string repo, [FromBody] IssueRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(repo))
                return BadRequest("Owner and repo are required");

            if (request == null)
                return BadRequest("Request body is required");

            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest("Issue title is required");

            try
            {
                var result = await _service.CreateIssue(owner, repo, request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating issue: {ex.Message}");
            }
        }

        [HttpGet("list-issues")]
        public async Task<IActionResult> GetIssues(string owner, string repo)
        {
            if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(repo))
                return BadRequest("Owner and repo are required");
            try
            {
                var issues = await _service.GetIssues(owner, repo);

                if (issues == null || !issues.Any())
                    return NotFound("No issues found for this repository");

                return Ok(new
                {
                    count = issues.Count,
                    data = issues
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching issues: {ex.Message}");
            }
        }
    }
}
