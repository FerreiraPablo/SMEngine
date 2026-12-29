namespace Engine.Values;

/// <summary>A mod installed: which, whether it is switched on, and which of its options the player switched.</summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonTolerant]
[Engine.Shared.NotForMods("The list of the mods installed, which the game keeps.")]
public sealed partial class InstalledModData
{
    /// <summary>Its id, which names its folder.</summary>
    public string Id { get; set; } = "";

    /// <summary>Whether it is switched on: laid over the assets.</summary>
    public bool On { get; set; }

    /// <summary>Each option the player switched, by its id, on or off; an option not here is as its mod's manifest has it.</summary>
    public Dictionary<string, bool>? Options { get; set; }
}
