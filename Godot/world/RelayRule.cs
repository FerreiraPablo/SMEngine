using Godot;

namespace Engine.World;

/// <summary>
/// One thing a <see cref="Relay"/> does on hearing a word: it puts a terrain patch in place or takes one away, at
/// once or at the terrain's own turn, sets the room's liquid moving or stills it, records facts, or says where the
/// player is kept in the view, recolours the room, or moves the view's edge. A rule does each thing it names, in the
/// order they are written here, and does nothing where a patch it is conditional on is not as it asks.
/// </summary>
[Tool]
[GlobalClass]
public partial class RelayRule : Resource
{
    /// <summary>The word that sets this off.</summary>
    [Export]
    public string Hears { get; set; } = "";

    /// <summary>The patch that must be in place as the word is heard for this rule to do anything, by name; empty for no such condition.</summary>
    [Export]
    public string OnlyIfPatchApplied { get; set; } = "";

    /// <summary>The patches of which none may be in place as the word is heard for this rule to do anything, by name.</summary>
    [Export]
    public Godot.Collections.Array<string> UnlessPatchApplied { get; set; } = [];

    /// <summary>The terrain patch put in place, by name; empty for none.</summary>
    [Export]
    public string AppliesPatch { get; set; } = "";

    /// <summary>The terrain patch taken away again, by name; empty for none.</summary>
    [Export]
    public string RevertsPatch { get; set; } = "";

    /// <summary>
    /// The terrain patch put in place at the terrain's own turn of the update (<see cref="Room.Play"/>), as the room's
    /// other changes of terrain in play are, by name; empty for none.
    /// </summary>
    [Export]
    public string PlaysPatch { get; set; } = "";

    /// <summary>
    /// The terrain patch taken away again at the terrain's own turn, by name, where it is in place as the word is
    /// heard; one not in place is left alone. Empty for none.
    /// </summary>
    [Export]
    public string PlaysRevertOf { get; set; } = "";

    /// <summary>
    /// The change to the terrain played from its start (<see cref="Room.Play"/>): the data file of a change's steps,
    /// each with the patch it puts in place or takes away, how long it stands and its sound
    /// (<see cref="Engine.Values.PatchSequenceData"/>). Empty for none.
    /// </summary>
    [Export]
    public string PlaysChange { get; set; } = "";

    /// <summary>
    /// Whether the room's liquid is sent toward <see cref="LiquidHeight"/> at <see cref="LiquidSpeed"/> after
    /// <see cref="LiquidDelay"/> (<see cref="Liquid.HeadFor"/>). A room with no liquid has nothing to send.
    /// </summary>
    [Export]
    public bool MovesLiquid { get; set; }

    /// <summary>The height the liquid is sent toward, in pixels from the room's top.</summary>
    [Export]
    public int LiquidHeight { get; set; }

    /// <summary>How fast the liquid goes there, in pixels an update.</summary>
    [Export]
    public double LiquidSpeed { get; set; }

    /// <summary>How many updates the liquid waits before it moves.</summary>
    [Export]
    public int LiquidDelay { get; set; }

    /// <summary>Whether the room's liquid is stilled (<see cref="Liquid.Still"/>).</summary>
    [Export]
    public bool StillsLiquid { get; set; }

    /// <summary>The facts recorded, by name.</summary>
    [Export]
    public Godot.Collections.Array<string> Records { get; set; } = [];

    /// <summary>
    /// Whether the player is kept in the view at <see cref="PlayerInView"/> from now on
    /// (<see cref="Room.KeepPlayerInViewAt"/>).
    /// </summary>
    [Export]
    public bool KeepsPlayerInView { get; set; }

    /// <summary>How many pixels from the view's left edge the player is then kept, facing right (X) and facing left (Y).</summary>
    [Export]
    public Vector2I PlayerInView { get; set; }

    /// <summary>Whether the player is kept in the view where the room's own setting has them again (<see cref="Room.PlayerInView"/>).</summary>
    [Export]
    public bool GivesViewBack { get; set; }

    /// <summary>
    /// The name the room is recoloured under (<see cref="Room.Recolour"/>): one change stands for each name, a later
    /// one under the same name taking its place. Empty for no recolouring.
    /// </summary>
    [Export]
    public string RecoloursAs { get; set; } = "";

    /// <summary>The data file of the steps of colours (<see cref="Engine.Values.ColourStepsData"/>) the change shown under <see cref="RecoloursAs"/> is one of; empty to take back what stands under that name.</summary>
    [Export]
    public string RecolourSteps { get; set; } = "";

    /// <summary>Which step of <see cref="RecolourSteps"/> is shown, counted from nought.</summary>
    [Export]
    public int RecolourStep { get; set; }

    /// <summary>Whether the view's left edge is moved to <see cref="ViewLeftEdge"/>, keeping its part of a pixel (<see cref="Camera.MoveLeftEdgeTo"/>).</summary>
    [Export]
    public bool MovesViewLeftEdge { get; set; }

    /// <summary>Where the view's left edge is put, in the room's pixels.</summary>
    [Export]
    public int ViewLeftEdge { get; set; }

    /// <summary>The word the room's liquid is told (<see cref="Liquid.Triggered"/>), where the room has one as the word is heard; empty for none.</summary>
    [Export]
    public string TellsLiquid { get; set; } = "";

    /// <summary>Whether the room's liquid, where it has one as the word is heard, is put at its low surface at once (<see cref="Liquid.PutAt"/>).</summary>
    [Export]
    public bool PutsLiquidLow { get; set; }

    /// <summary>The things beside it that are shown as the word is heard; each must be something drawn.</summary>
    [Export]
    public Godot.Collections.Array<NodePath> Shows { get; set; } = [];

    /// <summary>The things beside it that are put out of sight as the word is heard; each must be something drawn.</summary>
    [Export]
    public Godot.Collections.Array<NodePath> Hides { get; set; } = [];

    /// <summary>The things beside it that are told <see cref="TellsIfThereWord"/> as the word is heard, each only if it is in the room: one the room's conditions leave out is passed over.</summary>
    [Export]
    public Godot.Collections.Array<NodePath> TellsIfThere { get; set; } = [];

    /// <summary>The word those things are told.</summary>
    [Export]
    public string TellsIfThereWord { get; set; } = "";
}
