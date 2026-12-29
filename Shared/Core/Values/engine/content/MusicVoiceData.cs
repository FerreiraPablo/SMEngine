namespace Engine.Values;

/// <summary>One of the voices of a piece written as its notes: an instrument, and the way it is played.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MusicVoiceData
{
    /// <summary>What it sounds as: one of the game's instruments or the mod's own, by its name. Its file is <c>instruments/</c>, the name, and <c>.wav</c>: one channel of 16 bits, which at its own rate sounds the A of 440 Hz, A4. It is held by its loop; one with none is played once.</summary>
    public string Instrument { get; set; } = "";

    /// <summary>How long a note takes to come, in seconds, 10 at most; 0.004 if left out.</summary>
    public double? Attack { get; set; }

    /// <summary>How long a note held takes to fall to a fifth of itself, in seconds, 10 at most, 0 for one as loud for as long as it is held; as [the instrument's own](#instrumentdata) if left out.</summary>
    public double? Decay { get; set; }

    /// <summary>How long a note takes to fall to a fifth of itself once let go, in seconds, 10 at most; 0.12 if left out.</summary>
    public double? Release { get; set; }

    /// <summary>How far the pitch of a note held for more than a moment wavers, as a share of it, 1 at most; 0, not at all, if left out.</summary>
    public double? Waver { get; set; }
}
