namespace Engine.Values;

/// <summary>How the player moves in one medium: air, water, lava and the like.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class PlayerMediumData
{
    /// <summary>The speed gained falling, each update.</summary>
    public double Gravity { get; set; }

    /// <summary>The speed of falling gained no more than.</summary>
    public double FallSpeedLimit { get; set; }

    /// <summary>The speed up a jump begins with.</summary>
    public double JumpSpeed { get; set; }

    /// <summary>The speed up a boosted jump begins with; a plain jump's when not given.</summary>
    public double? BoostedJumpSpeed { get; set; }

    /// <summary>The speed up a wall jump begins with; a plain jump's when not given.</summary>
    public double? WallJumpSpeed { get; set; }

    /// <summary>The speed up a boosted wall jump begins with; a wall jump's when not given.</summary>
    public double? BoostedWallJumpSpeed { get; set; }

    /// <summary>The speed up a knockback begins with; none when not given.</summary>
    public double? KnockbackUpSpeed { get; set; }

    /// <summary>How the player moves across in each state of moving, by its name.</summary>
    public Dictionary<string, MoveData> Moves { get; set; } = [];

    /// <summary>
    /// Move values that stand in place of a state's own while the player can do something, by the name of what they
    /// must be able to do and then the state's name: a piece of equipment that, switched on, changes how they gain and
    /// lose speed. Of several they can do, the first written that names the state stands. None for a medium whose
    /// moves nothing changes.
    /// </summary>
    public Dictionary<string, Dictionary<string, MoveData>>? MovesWith { get; set; }

    /// <summary>The other speeds of the medium, each by its name.</summary>
    public Dictionary<string, double>? Speeds { get; set; }

    /// <summary>How many updates each picture is held longer in the medium.</summary>
    public int? PictureHold { get; set; }
}
