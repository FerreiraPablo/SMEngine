namespace Engine.Values;

/// <summary>
/// The light a thing carries: how far it reaches from the thing's place, across and down. A place is within it while it
/// is less than each reach from the thing, so the light is a box about it, as an enemy's senses are.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class LightData
{
    /// <summary>How far it reaches to either side, in pixels; a place exactly so far off is not within it.</summary>
    public int Across { get; set; }

    /// <summary>How far it reaches up and down, in pixels; a place exactly so far off is not within it.</summary>
    public int Down { get; set; }

    /// <summary>The ability the one carrying it must have for it to shine; none for a light that always does. It is the player's to say: a shot's and a room object's light always shine.</summary>
    public string? Needs { get; set; }
}
