namespace Engine.Values;

/// <summary>
/// What a repository's mod needs to be played with, <c>needs.json</c> in its <c>Release</c> folder (#4974): what its manifest
/// says of it once it is installed. None for a mod that needs nothing.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModNeedsData
{
    /// <summary>The version of what the game offers mods' code that its code is written for (<see cref="ModManifestData.Api"/>).</summary>
    public int? Api { get; set; }

    /// <summary>The mods it needs switched on beside it (<see cref="ModManifestData.Requires"/>).</summary>
    public List<string>? Requires { get; set; }

    /// <summary>The mods it cannot be beside (<see cref="ModManifestData.Conflicts"/>).</summary>
    public List<string>? Conflicts { get; set; }
}
