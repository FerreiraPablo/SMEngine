namespace Engine.Values;

/// <summary>How the words a thing of a room says over play are shown: their lettering, and where they stand from the thing that says them.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class SpokenLineStyleData
{
    /// <summary>The data file of the lettering the words are in.</summary>
    public string Font { get; set; } = "";

    /// <summary>How far above the place of the thing that says them the foot of the words lies, in pixels.</summary>
    public int Rise { get; set; }
}
