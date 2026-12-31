using D9bolic.Atlassian.Jira.API.Client;
using RestEase;

namespace D9bolic.Atlassian.Jira.Agile.API.Client;

[Header("Authorization", "Bearer")]
public interface IIssueClient
{
    [Get("/rest/agile/1.0/issue/{issueIdOrKey}")]
    Task<IssueBean> GetIssue([Path] string issueIdOrKey);
}
