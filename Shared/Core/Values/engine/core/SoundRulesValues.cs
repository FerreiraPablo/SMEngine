namespace Engine.Values;

/// <summary>
/// What a game's data file of its sounds' rules gives the plain way with sound: which sounds hold the channel they sound
/// on, and the music of an area whose rooms name none.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class SoundRulesValues
{
    /// <summary>The hold of each sound that has one, by the sound's name. A sound not named holds nothing and is of rank 0.</summary>
    public Dictionary<string, SoundHoldData> Holds { get; set; } = [];

    /// <summary>The music of each area that has its own, by the area: what plays in a room of it whose version names none.</summary>
    public Dictionary<string, string> AreaMusic { get; set; } = [];
}
