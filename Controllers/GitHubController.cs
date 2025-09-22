using Microsoft.AspNetCore.Mvc;
using prj_API;

namespace prj_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("{username}")]
        public async Task<IActionResult> GetRepos(string username)
        {
            var repos = await _gitHubService.GetReposAsync(username);

            var resultado = repos.Select(r => new
            {
                r.Name,
                r.Html_Url,
                DataCriacao = r.CreatedAt.ToString("dd/MM/yyyy HH:mm")
            });

            return Ok(resultado);
        }
    }
}
