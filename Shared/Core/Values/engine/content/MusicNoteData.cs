namespace Engine.Values;

/// <summary>A note of a piece written as its notes.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MusicNoteData
{
    /// <summary>The voice that plays it, by the piece's name for it.</summary>
    public string Voice { get; set; } = "";

    /// <summary>Its pitch: its letter, <c>#</c> or <c>b</c> if it is sharp or flat, and its octave, as <c>A4</c> (440 Hz), <c>F#5</c> or <c>Bb2</c>.</summary>
    public string Pitch { get; set; } = "";

    /// <summary>When it begins, in seconds from the piece's start.</summary>
    public double At { get; set; }

    /// <summary>How long it is held, in seconds.</summary>
    public double Lasts { get; set; }

    /// <summary>How many times as loud it is as a note that leaves this out, 100 at most. It tells only how loud the notes are against each other: the whole piece is played so that its loudest moment is half of the most a sound can be, and a quieter piece is asked for with less gain as it is played.</summary>
    public double? Gain { get; set; }

    /// <summary>Which side it is heard on: -1 the left, 1 the right, and 0, the middle, if left out.</summary>
    public double? Pan { get; set; }
}
