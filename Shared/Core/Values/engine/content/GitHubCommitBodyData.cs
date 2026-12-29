namespace Engine.Values;

/// <summary>What a commit is, of all GitHub gives of it: its tree.</summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonTolerant]
[Engine.Shared.NotForMods("What GitHub answers.")]
public sealed partial class GitHubCommitBodyData
{
    /// <summary>The tree of the repository's files at the commit.</summary>
    public GitHubTreeRefData Tree { get; set; } = new();
}
