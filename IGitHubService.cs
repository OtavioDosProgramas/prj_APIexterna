namespace prj_API
{
    public interface IGitHubService
    {
        Task<List<GitHubRepo>> GetReposAsync(string username);
    }

}
