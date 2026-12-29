namespace Engine.Values;

/// <summary>Where an escape's countdown stands with a mod's style of the HUD.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class LookHudCountdownData
{
    /// <summary>How far down it lies at the top of the display's middle.</summary>
    public int Top { get; set; }

    /// <summary>How far down it lies under the map, where the icons of what is carried have the middle.</summary>
    public int UnderMap { get; set; }
}
