namespace Engine.Looks;

/// <summary>
/// What a look may ask of the display that every game has, by name: each holds as the player has the display now
/// (<see cref="Core.GameDefinition.DisplayShows"/>). A game adds the conditions of its own to these.
/// </summary>
public static class DisplayConditions
{
    /// <summary>The lighting is on (<see cref="World.Look.Lighting"/>).</summary>
    public const string Lighting = "lighting";

    /// <summary>The effects are drawn in depth (<see cref="World.Look.InDepth"/>).</summary>
    public const string Effects3D = "effects_3d";

    /// <summary>SOFT FLASHES is on: every light that flashes moves by a fifth of its peak an update at most.</summary>
    public const string SoftFlashes = "soft_flashes";
}
