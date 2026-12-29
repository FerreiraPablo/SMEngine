namespace Engine.Values;

/// <summary>A tree a commit names: its hash.</summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonTolerant]
[Engine.Shared.NotForMods("What GitHub answers.")]
public sealed partial class GitHubTreeRefData
{
    /// <summary>Its hash.</summary>
    public string Sha { get; set; } = "";
}
