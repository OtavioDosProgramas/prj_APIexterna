using System.Text.Json.Serialization;

namespace prj_API
{
    public class GitHubRepo
    {
        public string Name { get; set; }
        public string Html_Url { get; set; }

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }
    }

}
