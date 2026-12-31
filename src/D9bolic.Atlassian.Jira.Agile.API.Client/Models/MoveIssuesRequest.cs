using Newtonsoft.Json;

namespace D9bolic.Atlassian.Jira.Agile.API.Client.Models;

public class MoveIssuesRequest
{
    [JsonProperty("issues")] public List<string> Issues { get; set; }
}
