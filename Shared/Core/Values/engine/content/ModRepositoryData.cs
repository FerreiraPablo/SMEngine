namespace Engine.Values;

/// <summary>
/// A repository's list of its mods, <c>Mods/mods.json</c> (#4860): each mod it holds, by its id. A mod has no versions: its
/// files are in <c>Mods/&lt;id&gt;/Release/</c>, as they are now, and what else is kept in <c>Mods/&lt;id&gt;/</c>, beside
/// <c>Release</c>, is never downloaded. What a mod needs beside it is in that folder (<see cref="ModNeedsData"/>).
/// </summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonTolerant]
public sealed partial class ModRepositoryData
{
    /// <summary>Each mod, by its id.</summary>
    public Dictionary<string, RepositoryModData> Mods { get; set; } = [];
}
