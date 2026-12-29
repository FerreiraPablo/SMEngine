namespace Engine.Values;

/// <summary>A git tree, a folder, as GitHub's API gives it: what is in it, and whether GitHub gave all of it.</summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonTolerant]
[Engine.Shared.NotForMods("What GitHub answers.")]
public sealed partial class GitHubTreeData
{
    /// <summary>Its hash.</summary>
    public string Sha { get; set; } = "";

    /// <summary>What is in it; asked for whole, everything beneath it.</summary>
    public List<GitHubTreeEntryData> Tree { get; set; } = [];

    /// <summary>Whether GitHub left some of it out, as it does past its limit.</summary>
    public bool Truncated { get; set; }
}
