namespace Engine.Values;

/// <summary>
/// A pass of a look's: a picture of its own, so many cells across and down, that its shader draws anew each frame in which
/// play has moved on, from what it drew before (<c>last</c>), as a simulation steps. It lies over a part of the room, which
/// its shader and every pen of the look are told, and every pen's shader reads it as <c>pass_&lt;name&gt;</c>.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class LookPassData
{
    /// <summary>The shader that draws it, by its file's path: a canvas shader in the look's own folder, a <c>.gdshader</c>.</summary>
    public string Shader { get; set; } = "";

    /// <summary>How many cells across it is.</summary>
    public int Width { get; set; }

    /// <summary>How many cells down it is.</summary>
    public int Height { get; set; }

    /// <summary>The part of the room it lies over: what the display shows, which moves with the view, or the whole room.</summary>
    public PenCovers Covers { get; set; }

    /// <summary>
    /// The rooms of its look's it is made in, each by its file's path, as the look's own are named: none for every room the look is
    /// shown in. In any other it is not made, drawn or handed to a shader, and its look's code asks for it there in vain.
    /// </summary>
    public List<string>? Rooms { get; set; }

    /// <summary>Whether each cell holds more than 8 bits a colour, as a simulation needs that adds small amounts up; not where it is left out.</summary>
    public bool? Precise { get; set; }

    /// <summary>Whether its shader is given where the room is solid, a texel a tile (<c>look:solid</c>), as a pen's is; not where it is left out.</summary>
    public bool? ReadsSolid { get; set; }

    /// <summary>
    /// Whether its shader is given the room's tiles and the picture laid behind it as the game draws them (<c>look:tiles</c>),
    /// made for the room once and shared by every pass that asks; not where it is left out.
    /// </summary>
    public bool? ReadsTiles { get; set; }

    /// <summary>What its shader is given at first, each by the name of its uniform, as a pen's are.</summary>
    public Dictionary<string, List<double>>? Values { get; set; }

    /// <summary>
    /// How many rounds it is drawn for each update of the look clock, each round from the picture the round before drew, its
    /// shader told which round of the frame it is (<c>pass_round</c>, from nought) and how many the frame draws
    /// (<c>pass_rounds</c>): as a simulation that settles a field takes several steps a frame. Where it is left out it is
    /// drawn once a frame, however many updates the frame played (<c>steps</c>).
    /// </summary>
    public int? Rounds { get; set; }

    /// <summary>
    /// Whether it rests until its look's code has it drawn (<c>pass:set_resting</c>): its pictures are not made as the room is entered,
    /// and it is not drawn. Where it is left out it is drawn from the first.
    /// </summary>
    public bool? AtRest { get; set; }

    /// <summary>
    /// The other passes of its look whose pictures its shader reads, each by its name, as <c>pass_&lt;name&gt;</c> and the part
    /// of the room it lies over as <c>pass_&lt;name&gt;_area</c>, as a pen's does: one before it in the look's data as drawn this
    /// frame, one after it as drawn the frame before. None where it reads none.
    /// </summary>
    public List<string>? Reads { get; set; }
}
