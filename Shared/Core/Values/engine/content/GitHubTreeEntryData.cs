namespace Engine.Values;

/// <summary>A file or folder in a git tree: where it lies, which it is, its hash, and a file's size.</summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonTolerant]
[Engine.Shared.NotForMods("What GitHub answers.")]
public sealed partial class GitHubTreeEntryData
{
    /// <summary>Its path in the tree, '/' between its folders.</summary>
    public string Path { get; set; } = "";

    /// <summary>What it is: <c>blob</c> a file, <c>tree</c> a folder, <c>commit</c> a submodule.</summary>
    public string Type { get; set; } = "";

    /// <summary>Its git hash: of a file, the SHA-1 of "blob", its length, a zero byte, and its bytes.</summary>
    public string Sha { get; set; } = "";

    /// <summary>A file's size in bytes, which a download of it is measured against (#4926); a folder has none.</summary>
    public long? Size { get; set; }
}
