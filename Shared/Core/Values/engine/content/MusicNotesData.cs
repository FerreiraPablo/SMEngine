namespace Engine.Values;

/// <summary>A piece of music written as its notes, which the game plays on the game's instruments or the mod's own. Its times are in seconds, not in updates: sound goes on by its own clock, and a note's coming is far shorter than an update.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MusicNotesData
{
    /// <summary>How long the piece is, in seconds, more than 0 and 10 at most. Whatever still sounds then is cut off.</summary>
    public double Length { get; set; }

    /// <summary>How long it fades for at its end, in seconds, 10 at most; 0, not at all, if left out. Leave it out of a piece that loops, which would fade before each time round.</summary>
    public double? Fade { get; set; }

    /// <summary>The echo of the whole piece; none if left out.</summary>
    public MusicEchoData? Echo { get; set; }

    /// <summary>What plays the notes, by the names the piece's notes call them: each an instrument and the way it is played, so one instrument may be several voices.</summary>
    public Dictionary<string, MusicVoiceData> Voices { get; set; } = [];

    /// <summary>The notes, in any order.</summary>
    public List<MusicNoteData> Notes { get; set; } = [];
}
