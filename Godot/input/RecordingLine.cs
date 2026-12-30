namespace Engine.Input;

/// <summary>
/// A line of a recording after its first (<see cref="InputRecording"/>), in an update: the actions held in it, the
/// buttons that went down and what of the pointer changed; the size of the picture, as it changes; or a room the player
/// comes into, and by what.
/// </summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonLine]
[Engine.Shared.NotForMods("A recording of the player's input.")]
public sealed partial class RecordingLine
{
    /// <summary>The update, counting from 1.</summary>
    public long Update { get; set; }

    /// <summary>The names of the actions held, in order of their names.</summary>
    public List<string>? Held { get; set; }

    /// <summary>The devices' buttons that went down, in the order they went down; with <see cref="Held"/>.</summary>
    public List<string>? Buttons { get; set; }

    /// <summary>
    /// The names of the inputs held in the update before too, but let go and pressed again between the two
    /// (<see cref="InputSample.PressedAgain"/>), in order of their names; with <see cref="Held"/>, and none in an update with none.
    /// </summary>
    public List<string>? Again { get; set; }

    /// <summary>
    /// Where the pointer came to stand, in the game's pixels: across and down; with <see cref="Held"/>, in an update it
    /// moved in, and none in one it did not (<see cref="Pointer.Moved"/>).
    /// </summary>
    public List<int>? Pointer { get; set; }

    /// <summary>Whether the pointer was pressed; with <see cref="Held"/>, true in an update it was, none in one it was not.</summary>
    public bool? Press { get; set; }

    /// <summary>Whether the pointer asked to go back; with <see cref="Held"/>, true in an update it did, none in one it did not.</summary>
    public bool? Back { get; set; }

    /// <summary>The steps the pointer's wheel turned; with <see cref="Held"/>, in an update it turned in, none in one it did not.</summary>
    public int? Wheel { get; set; }

    /// <summary>Whether the pointer's press was a tap; with <see cref="Held"/>, true in an update it was, none in one it was not.</summary>
    public bool? Tap { get; set; }

    /// <summary>The way a finger was swiped (<see cref="Input.Swipe"/>); with <see cref="Held"/>, in an update one was, none in one none was.</summary>
    public Swipe? Swipe { get; set; }

    /// <summary>Whether the pointer was held down; with <see cref="Held"/>, true in an update it was, none in one it was not.</summary>
    public bool? Down { get; set; }

    /// <summary>
    /// Where the fingers on a touch screen are (#4814, #4846), each across and down, and its number; with
    /// <see cref="Held"/>, in an update they are not as they were in the update before, and none in one they are.
    /// </summary>
    public List<List<int>>? Touches { get; set; }

    /// <summary>
    /// How far each input a whole stick is on is pushed (<see cref="InputSample.Pushes"/>), by its name, across and down in 256ths of
    /// the stick's reach; with <see cref="Held"/>, in an update they are not as they were in the update before, and none in one they are.
    /// </summary>
    public Dictionary<string, List<int>>? Pushes { get; set; }

    /// <summary>
    /// The controllers the player has (<see cref="InputSample.Devices"/>): under "held" the one held and under "played" the one played
    /// on, each its kind's id and what its buttons are taken to be labelled (<see cref="FaceLabels"/>), one there is none of left
    /// out; with <see cref="Held"/>, in an update they are not as they were in the update before, and none in one they are. A
    /// recording made before they were written has none, and is played with no controller.
    /// </summary>
    public Dictionary<string, List<string>>? Controllers { get; set; }

    /// <summary>The scene of the room the player came into.</summary>
    public string? Room { get; set; }

    /// <summary>The entry the player came into <see cref="Room"/> by, "" for a place given.</summary>
    public string? Entry { get; set; }

    /// <summary>The size of the picture, in the game's pixels: its width and its height.</summary>
    public List<int>? Screen { get; set; }
}
