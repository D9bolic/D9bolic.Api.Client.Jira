using D9bolic.Atlassian.Jira.Agile.API.Client.Models;
using D9bolic.Atlassian.Jira.API.Client;
using RestEase;

namespace D9bolic.Atlassian.Jira.Agile.API.Client;

[Header("Authorization", "Bearer")]
public interface ISprintClient
{
    [Get("/rest/agile/1.0/board/{boardId}/sprint")]
    Task<SearchResult<Sprint>> GetForBoard([Path] int boardId, [Query] int startAt, [Query] int maxResults,
        [Query] string state);

    [Get("/rest/agile/1.0/sprint/{sprintId}")]
    Task<Sprint> GetSprint([Path] int sprintId);

    [Get("/rest/agile/1.0/board/{boardId}/sprint/{sprintId}/issue")]
    Task<SearchResults> GetIssues([Path] int boardId, [Path] int sprintId, [Query] int startAt, [Query] int maxResults,
        [Query] string jql, [Query] string expand = null);

    [Post("/rest/agile/1.0/sprint/{sprintId}/issue")]
    Task MoveToSprint([Path] int sprintId, [Body] MoveIssuesRequest request);
}
