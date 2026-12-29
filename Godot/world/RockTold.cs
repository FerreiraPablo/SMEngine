namespace Engine.World;

/// <summary>How a terrain tells which of its tiles are rock, as light meets them (<see cref="Terrain.RockToldBy"/>).</summary>
public enum RockTold
{
    /// <summary>By each tile's kind: a solid tile is rock and an open one is not, and all a tile's picture draws is its rock.</summary>
    ByKind,

    /// <summary>
    /// By how the room shows its tile pictures (<see cref="RockByPictures"/>): for tiles drawn without regard to what
    /// they are, where a wall a player walks through is drawn as the wall beside it and a wall that holds them is drawn
    /// as the open.
    /// </summary>
    ByPictures,
}
