namespace Engine.Values;

/// <summary>A commit as GitHub's API gives it, of all it gives: its hash and its tree's (#4860).</summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonTolerant]
[Engine.Shared.NotForMods("What GitHub answers.")]
public sealed partial class GitHubCommitData
{
    /// <summary>Its hash.</summary>
    public string Sha { get; set; } = "";

    /// <summary>What it is: the tree it holds.</summary>
    public GitHubCommitBodyData Commit { get; set; } = new();
}
