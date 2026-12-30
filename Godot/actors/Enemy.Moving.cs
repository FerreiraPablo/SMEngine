using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Engine.Actors;

public abstract partial class Enemy
{
    /// <summary>
    /// Moves the enemy across by its speed and returns what happened. No solid stops an enemy but one that stands as
    /// part of the room, whatever the options say of solids.
    /// </summary>
    /// <summary>
    /// How its moves are tried against the room's blocks, unless a move says otherwise: the way the game's definition
    /// gives for its enemies (<see cref="GameDefinition.EnemyMoves"/>).
    /// </summary>
    protected virtual MoveOptions Moves => Room.Definition.EnemyMoves;

    /// <summary>How its moves across are tried, unless a move says otherwise (<see cref="GameDefinition.EnemyMovesAcross"/>).</summary>
    protected virtual MoveOptions MovesAcross => Room.Definition.EnemyMovesAcross;

    /// <summary>
    /// Moves it across by <paramref name="distance"/>, leftward when less than nothing, and says what stopped it:
    /// tried as its moves across are (<see cref="MovesAcross"/>), or as <paramref name="options"/> say.
    /// </summary>
    /// <param name="distance">How far, in pixels; less than nothing for leftward.</param>
    /// <param name="options">How the move is tried; as the game's enemies move across where none is given.</param>
    /// <returns>How far it went, and what stopped it.</returns>
    protected virtual MoveResult MoveAcrossBy(Pixels distance, MoveOptions? options = null) =>
        Room.Mover.MoveAcross(MovingBody(), distance, options ?? MovesAcross);

    /// <summary>
    /// Moves it down by <paramref name="distance"/>, upward when less than nothing, and says what stopped it: tried
    /// as its moves are (<see cref="Moves"/>), or as <paramref name="options"/> say.
    /// </summary>
    /// <param name="distance">How far, in pixels; less than nothing for upward.</param>
    /// <param name="options">How the move is tried; as the game's enemies move where none is given.</param>
    /// <returns>How far it went, and what stopped it.</returns>
    protected virtual MoveResult MoveDownBy(Pixels distance, MoveOptions? options = null) =>
        Room.Mover.MoveDown(MovingBody(), distance, options ?? Moves);

    /// <summary>Whether it stands on the room's blocks, by the way its moves are tried.</summary>
    [ModName("is_on_ground_as_enemies_move")]
    protected virtual bool IsOnGround => Room.Mover.IsOnGround(MovingBody(), Moves);

    /// <summary>
    /// Settles it on the sloped ground it stands in: a move across of no length, tried as its moves down are, which
    /// brings it to the slope's surface where it has sunk into it.
    /// </summary>
    protected virtual void SettleOnSlope() => Room.Mover.MoveAcross(MovingBody(), Pixels.Zero, Moves);

    /// <summary>Moves it across by its speed, as <paramref name="options"/> say, past any solid that is no part of the room.</summary>
    /// <param name="options">How it takes slopes, blocks and ways out as it moves.</param>
    /// <returns>How far it went, and what stopped it.</returns>
    [ModName("move_across_at_speed")]
    protected virtual MoveResult MoveAcross(MoveOptions options) =>
        Room.Mover.MoveAcross(RequireBody(), Velocity.X, options with { StoppedBySolids = false });

    /// <summary>Moves the enemy down by its speed and returns what happened; as across, no solid but the room's stops it.</summary>
    /// <param name="options">How it takes slopes, blocks and ways out as it moves.</param>
    /// <returns>How far it went, and what stopped it.</returns>
    [ModName("move_down_at_speed")]
    protected virtual MoveResult MoveDown(MoveOptions options) =>
        Room.Mover.MoveDown(RequireBody(), Velocity.Y, options with { StoppedBySolids = false });

    /// <summary>
    /// Whether the player stands on the enemy's solid collider: the two overlap across, the player's feet are no
    /// more than <paramref name="feetAbove"/> pixels over its top, and the middle of the player, reckoned that many
    /// pixels lower, lies above the collider's own. So a rider sunk into the top rides still, until their middle
    /// passes the collider's, and one that close over it rides already. How close is the game's to say, and may be
    /// one enemy's own.
    /// </summary>
    /// <param name="feetAbove">How far above its top the player's feet may be, in pixels, and still be on it.</param>
    /// <returns>True while the player stands on it.</returns>
    protected virtual bool IsRiddenByPlayer(int feetAbove) => Solid is { } solid && Riders.IsRidden(solid, Room.Player, feetAbove);

    /// <summary>
    /// Makes a move of its own and takes whoever stands on it along: it asks whether the player rides it
    /// (<see cref="IsRiddenByPlayer"/>), runs <paramref name="move"/>, and gives the rider the whole pixels it went
    /// (<see cref="ShiftPlayer"/>). The rider is the one who stood on it before it moved, unless
    /// <paramref name="riddenWhereItComes"/> asks for the one who stands on it where it then is.
    /// </summary>
    /// <param name="feetAbove">How far above its top the player's feet may be, in pixels, and still be on it.</param>
    /// <param name="move">What moves the enemy.</param>
    /// <param name="riddenWhereItComes">Whether one who is on it only once it has moved is taken along too.</param>
    protected virtual void MoveWithRider(int feetAbove, Action move, bool riddenWhereItComes = false)
    {
        ArgumentNullException.ThrowIfNull(move);
        bool ridden = !riddenWhereItComes && IsRiddenByPlayer(feetAbove);
        PixelPosition before = Position;
        move();
        if (riddenWhereItComes ? IsRiddenByPlayer(feetAbove) : ridden)
            ShiftPlayer(PixelOffset.FromWhole(Position.X.Whole - before.X.Whole, Position.Y.Whole - before.Y.Whole));
    }

    /// <summary>
    /// Gives the player <paramref name="offset"/> to move by: for an enemy that takes its rider with it, or pushes
    /// whoever it meets. In its own turn, before the player has moved, the offset becomes part of the player's own
    /// move of that update (<see cref="Player.MoveFromOutside"/>), so the enemies whose turns come after meet
    /// the player where they were; given at any other time it moves them at once, as far as terrain lets them go.
    /// </summary>
    /// <param name="offset">How far to move them, in pixels across and down.</param>
    protected virtual void ShiftPlayer(PixelOffset offset) => Riders.Carry(Room.Player, offset);
}
