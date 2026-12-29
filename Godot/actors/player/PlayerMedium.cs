using Engine.Content;
using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// How the player moves in one medium: air, or a liquid that hinders them. It holds the pull of gravity, the speeds a
/// jump starts with, and the move values of each thing the player can be doing. It may hold each picture of the
/// player's timed changes (a turn, a change of posture) some updates longer. A player with no medium of a liquid's name moves in that liquid as in air, slowed by the liquid's
/// own share.
/// </summary>
/// <remarks>
/// <code>
/// "air": { "gravity": 0.109375, "fall_speed_limit": 5, "jump_speed": 4.875, "boosted_jump_speed": 6,
///          "wall_jump_speed": 4.625, "boosted_wall_jump_speed": 5.5, "knockback_up_speed": 5,
///          "moves": { "running": { "acceleration": 0.1875, "top_speed": 2.75, "deceleration": 0.5 } },
///          "speeds": { "bounce": 1 }, "picture_hold": 3 }
/// </code>
/// </remarks>
public sealed class PlayerMedium
{
    /// <summary>The name of air, the medium the player is in when no liquid hinders them.</summary>
    public const string Air = "air";

    /// <summary>The medium's name: "air", or the name of a liquid type.</summary>
    public string MediumName { get; set; } = Air;

    /// <summary>The downward speed gained each update while in the air or sinking.</summary>
    public Pixels Gravity { get; set; } = Pixels.FromNumber(0.125);

    /// <summary>The fastest the player falls.</summary>
    public Pixels FallSpeedLimit { get; set; } = Pixels.FromNumber(5);

    /// <summary>The upward speed a jump starts with.</summary>
    public Pixels JumpSpeed { get; set; } = Pixels.FromNumber(4.5);

    /// <summary>The upward speed a jump starts with while the player's jump-boosting equipment is switched on.</summary>
    public Pixels BoostedJumpSpeed { get; set; } = Pixels.FromNumber(4.5);

    /// <summary>The upward speed a wall jump starts with.</summary>
    public Pixels WallJumpSpeed { get; set; } = Pixels.FromNumber(4);

    /// <summary>The upward speed a wall jump starts with while the player's jump-boosting equipment is switched on.</summary>
    public Pixels BoostedWallJumpSpeed { get; set; } = Pixels.FromNumber(4);

    /// <summary>The upward speed a hit knocks the player back with.</summary>
    public Pixels KnockbackUpSpeed { get; set; } = Pixels.FromNumber(2);

    /// <summary>The move values of each thing the player can be doing, by the state's name.</summary>
    public Dictionary<string, MoveValues> Moves { get; } = new(StringComparer.Ordinal);

    /// <summary>Any further speeds a game's own states use in this medium, by name.</summary>
    public Dictionary<string, Pixels> Speeds { get; } = new(StringComparer.Ordinal);

    /// <summary>How many updates longer the medium holds each picture of the player's timed changes; nought in a medium that holds them no longer.</summary>
    public int PictureHold { get; set; }

    /// <summary>
    /// Move values that stand in place of a state's own while the player can do something, in the order written: what
    /// they must be able to do, and the values by the state's name (<see cref="Engine.Values.PlayerMediumData.MovesWith"/>).
    /// </summary>
    public List<(string Ability, Dictionary<string, MoveValues> Moves)> MovesWith { get; } = [];

    /// <summary>
    /// The move values of the state named <paramref name="state"/> for a player who has <paramref name="inventory"/>:
    /// those of the first thing they can do that gives the state values of its own (<see cref="MovesWith"/>), or the
    /// state's own.
    /// </summary>
    /// <param name="state">The name, as <see cref="PlayerState.RunningMoves"/>.</param>
    /// <param name="inventory">What the player has, and so can do.</param>
    /// <exception cref="InvalidOperationException">The medium has no move values for that state.</exception>
    public MoveValues MovesFor(string state, Inventory inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        foreach ((string ability, Dictionary<string, MoveValues> moves) in MovesWith)
        {
            if (inventory.Can(ability) && moves.TryGetValue(state, out MoveValues? with))
                return with;
        }

        return MovesFor(state);
    }

    /// <summary>The move values of the state named <paramref name="state"/>.</summary>
    /// <param name="state">The name, as <see cref="PlayerState.RunningMoves"/>.</param>
    /// <exception cref="InvalidOperationException">The medium has no move values for that state.</exception>
    public MoveValues MovesFor(string state) =>
        Moves.TryGetValue(state, out MoveValues? values)
            ? values
            : throw new InvalidOperationException($"The player's medium \"{MediumName}\" has no move values for \"{state}\".");

    /// <summary>The further speed named <paramref name="name"/>.</summary>
    /// <param name="name">The name the game's data gives it, as "bounce".</param>
    /// <exception cref="InvalidOperationException">The medium has no speed of that name.</exception>
    public Pixels Speed(string name) =>
        Speeds.TryGetValue(name, out Pixels speed)
            ? speed
            : throw new InvalidOperationException($"The player's medium \"{MediumName}\" has no speed named \"{name}\".");

    /// <summary>
    /// A medium like this one in every value, its move values and speeds its own: what a game's other rules of
    /// movement start from, changing only what those rules change.
    /// </summary>
    public PlayerMedium Copied()
    {
        var copy = new PlayerMedium
        {
            MediumName = MediumName, Gravity = Gravity, FallSpeedLimit = FallSpeedLimit, JumpSpeed = JumpSpeed,
            BoostedJumpSpeed = BoostedJumpSpeed, WallJumpSpeed = WallJumpSpeed, BoostedWallJumpSpeed = BoostedWallJumpSpeed,
            KnockbackUpSpeed = KnockbackUpSpeed, PictureHold = PictureHold,
        };
        foreach ((string state, MoveValues values) in Moves)
            copy.Moves[state] = values;
        foreach ((string ability, Dictionary<string, MoveValues> moves) in MovesWith)
            copy.MovesWith.Add((ability, moves.ToDictionary(move => move.Key, move => move.Value)));
        foreach ((string name, Pixels speed) in Speeds)
            copy.Speeds[name] = speed;
        return copy;
    }

    /// <summary>
    /// A plain medium of air, with move values for each of the engine's states: what a player moves by when their
    /// scene and data file give them no mediums of their own.
    /// </summary>
    public static PlayerMedium Plain()
    {
        var medium = new PlayerMedium();
        static MoveValues Values(double acceleration, double top, double deceleration) => MoveValues.Of(acceleration, top, deceleration);
        medium.Moves[PlayerState.StandingMoves] = Values(0.25, 0, 0.5);
        medium.Moves[PlayerState.RunningMoves] = Values(0.25, 2, 0.5);
        medium.Moves[PlayerState.TurningMoves] = Values(0.25, 0, 0.5);
        medium.Moves[PlayerState.CrouchingMoves] = Values(0.25, 0, 0.5);
        medium.Moves[PlayerState.JumpingMoves] = Values(0.25, 2, 0.5);
        medium.Moves[PlayerState.FallingMoves] = Values(0.25, 2, 0.5);
        medium.Moves[PlayerState.WallJumpingMoves] = Values(0.25, 2, 0.5);
        medium.Moves[PlayerState.CrawlingMoves] = Values(0.25, 1.5, 0.5);
        medium.Moves[PlayerState.CrawlingInAirMoves] = Values(0.25, 1.5, 0.5);
        medium.Moves[PlayerState.CrawlingJumpingMoves] = Values(0.25, 1.5, 0.5);
        medium.Moves[PlayerState.KnockedBackMoves] = Values(1.5, 1.5, 0.5);
        medium.Moves[PlayerState.ChangingPostureMoves] = Values(0.25, 2, 0.5);
        return medium;
    }

    /// <summary>The medium named <paramref name="name"/> that <paramref name="data"/> writes.</summary>
    /// <param name="name">"air", or the name of a liquid type.</param>
    /// <param name="data">Its values, each number of pixels turned into an exact speed here, as it is read; a jump's other speeds left out are the plain jump's, and a knockback's left out is none.</param>
    public static PlayerMedium From(string name, PlayerMediumData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var medium = new PlayerMedium
        {
            MediumName = name,
            Gravity = Pixels.FromNumber(data.Gravity),
            FallSpeedLimit = Pixels.FromNumber(data.FallSpeedLimit),
            JumpSpeed = Pixels.FromNumber(data.JumpSpeed),
            WallJumpSpeed = Pixels.FromNumber(data.WallJumpSpeed ?? data.JumpSpeed),
            KnockbackUpSpeed = Pixels.FromNumber(data.KnockbackUpSpeed ?? 0),
        };
        medium.BoostedJumpSpeed = data.BoostedJumpSpeed is { } boosted ? Pixels.FromNumber(boosted) : medium.JumpSpeed;
        medium.BoostedWallJumpSpeed = data.BoostedWallJumpSpeed is { } boostedOffWall ? Pixels.FromNumber(boostedOffWall) : medium.WallJumpSpeed;
        foreach ((string state, MoveData values) in data.Moves)
            medium.Moves[state] = MoveValues.From(values);
        foreach ((string ability, Dictionary<string, MoveData> moves) in data.MovesWith ?? [])
            medium.MovesWith.Add((ability, moves.ToDictionary(move => move.Key, move => MoveValues.From(move.Value))));
        foreach ((string speed, double value) in data.Speeds ?? [])
            medium.Speeds[speed] = Pixels.FromNumber(value);
        if (data.PictureHold is { } hold)
            medium.PictureHold = hold;
        return medium;
    }
}
