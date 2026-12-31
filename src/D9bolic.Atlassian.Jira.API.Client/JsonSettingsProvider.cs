using D9bolic.API.Client.Generator.Serialization.JSON.NewtSoft;
using Newtonsoft.Json;

namespace D9bolic.Atlassian.Jira.API.Client;

[SettingsProvider]
internal static class JsonSettingsProvider
{
    [SettingsProvider] public static JsonSerializerSettings Settings => new JsonSerializerSettings();
}
