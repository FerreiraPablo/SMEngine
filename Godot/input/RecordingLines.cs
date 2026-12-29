namespace Engine.Input;

/// <summary>
/// The first line of a recording (<see cref="InputRecording"/>): what the session starts from, the player's files as
/// they stood, each as its text.
/// </summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonLine]
[Engine.Shared.NotForMods("A recording of the player's input.")]
public sealed partial class RecordingStart
{
    /// <summary>The form of the recording: <see cref="InputRecording.Form"/> for one written now; 1 and 2, the earlier forms, are still played.</summary>
    public int Recording { get; set; }

    /// <summary>The game's version that made the recording.</summary>
    public string? Version { get; set; }

    /// <summary>When the recording started, as a round-trip date and time.</summary>
    public string? Started { get; set; }

    /// <summary>The player's files, by their path within the player's folder, each its text; in every form but the first.</summary>
    public Dictionary<string, string>? Files { get; set; }

    /// <summary>The mods that change play the session started with, first first; missing in a recording made before they were kept, which is played with none (#4974).</summary>
    public List<Content.RecordedMod>? Mods { get; set; }

    /// <summary>The options file's text, or none; in the first form alone.</summary>
    public string? Options { get; set; }

    /// <summary>The saves, by their names, each its text; in the first form alone.</summary>
    public Dictionary<string, string>? Saves { get; set; }
}
