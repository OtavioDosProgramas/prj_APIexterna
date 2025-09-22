using System.Text.Json;

namespace prj_API
{
    public class GitHubService : IGitHubService
    {
        private readonly HttpClient _httpClient;

        public GitHubService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://api.github.com/");
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "ASP.NET Core App");
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/vnd.github.v3+json");
        }

        public async Task<List<GitHubRepo>> GetReposAsync(string username)
        {
            var response = await _httpClient.GetAsync($"users/{username}/repos");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<GitHubRepo>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }

}
