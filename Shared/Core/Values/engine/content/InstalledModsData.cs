namespace Engine.Values;

/// <summary>
/// The mods installed in the game's data (#4860), in the player's order, the first laid over the rest, and the places
/// the player added to find mods in.
/// </summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonTolerant]
[Engine.Shared.NotForMods("The list of the mods installed, which the game keeps.")]
public sealed partial class InstalledModsData
{
    /// <summary>Each mod installed, first first.</summary>
    public List<InstalledModData> Mods { get; set; } = [];

    /// <summary>The places the player added to find mods in, beside the game's own, in the order they were added.</summary>
    public List<string> Sources { get; set; } = [];
}
