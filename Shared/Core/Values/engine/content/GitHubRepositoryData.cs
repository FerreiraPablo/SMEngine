namespace Engine.Values;

/// <summary>A repository as GitHub's API gives it, of all it gives: its name as GitHub writes it, <c>owner/repository</c>.</summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonTolerant]
[Engine.Shared.NotForMods("What GitHub answers.")]
public sealed partial class GitHubRepositoryData
{
    /// <summary>Its owner's name and its own, as GitHub writes them, whatever case they were asked for in.</summary>
    public string FullName { get; set; } = "";
}
