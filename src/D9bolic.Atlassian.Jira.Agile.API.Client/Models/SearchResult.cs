namespace D9bolic.Atlassian.Jira.Agile.API.Client.Models;

/// <summary>
/// The result of a JQL search.
/// </summary>
public class SearchResult<T>
{
    /// <summary>
    /// Issues.
    /// </summary>
    [Newtonsoft.Json.JsonProperty("values", Required = Newtonsoft.Json.Required.DisallowNull,
        NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
    public System.Collections.Generic.ICollection<T> Values { get; set; }

    /// <summary>
    /// MaxResults.
    /// </summary>
    [Newtonsoft.Json.JsonProperty("maxResults", Required = Newtonsoft.Json.Required.DisallowNull,
        NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
    public int MaxResults { get; set; }

    /// <summary>
    /// StartAt.
    /// </summary>
    [Newtonsoft.Json.JsonProperty("startAt", Required = Newtonsoft.Json.Required.DisallowNull,
        NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
    public int StartAt { get; set; }

    /// <summary>
    /// Total.
    /// </summary>
    [Newtonsoft.Json.JsonProperty("total", Required = Newtonsoft.Json.Required.DisallowNull,
        NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore)]
    public int Total { get; set; }
}
