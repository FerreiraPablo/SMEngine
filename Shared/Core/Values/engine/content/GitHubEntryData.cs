namespace Engine.Values;

/// <summary>One thing in a folder as GitHub lists it: its name, whether it is a file, and its size, of all it gives.</summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonTolerant]
[Engine.Shared.NotForMods("What GitHub answers.")]
public sealed partial class GitHubEntryData
{
    /// <summary>Its name within the folder.</summary>
    public string Name { get; set; } = "";

    /// <summary>What it is: "file" for a file.</summary>
    public string Type { get; set; } = "";

    /// <summary>How many bytes it holds.</summary>
    public long Size { get; set; }
}
