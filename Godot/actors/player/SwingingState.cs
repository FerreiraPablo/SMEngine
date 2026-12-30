using Engine.Mods;
using Engine.Shared;
using Engine.Values;
using Engine.World;

namespace Engine.Actors;

/// <summary>
/// Swinging: one of the player's blows, as their values give it (<see cref="PlayerValues.Swing"/>,
/// <see cref="PlayerValues.Swings"/>), struck from where they stand or, for one struck in the air
/// (<see cref="SwingData.InAir"/>), as they fall. It goes through its poses, each held for its updates, and in each strikes
/// whatever can be hit in that pose's box, which lies ahead of them whichever way they face. A thing is struck once
/// in a swing. What it hurts is pushed back, where the swing pushes (<see cref="Hit.Knockback"/>), and play stops for
/// a few updates as it lands, where the swing stops it (<see cref="Room.StopBriefly"/>). The player stands where they
/// are through one struck standing, and stands again when it ends. Through one struck in the air they go on moving as
/// one falling does, are sent upward as it hurts something, where it bounces (<see cref="SwingData.Bounce"/>), fall on
/// when it ends, and land out of it where they come down before then.
/// </summary>
[ModOverridable]
public partial class SwingingState : PlayerState
{
    /// <summary>The swing struck; null for the player's plain one, as their values have it.</summary>
    private readonly SwingData? _swing;

    /// <summary>A swing.</summary>
    /// <param name="swing">The swing struck; null for the player's plain one (<see cref="PlayerValues.Swing"/>).</param>
    public SwingingState(SwingData? swing = null) => _swing = swing;

    /// <summary>The swing struck by <paramref name="owner"/>.</summary>
    /// <param name="owner">The player.</param>
    /// <returns>The swing.</returns>
    /// <exception cref="InvalidOperationException">The state was given no swing and the player's values have no plain one.</exception>
    public virtual SwingData SwingOf(Player owner) =>
        _swing ?? owner.Values.Swing ?? throw new InvalidOperationException("The player swings, and their values give them no swing.");

    /// <summary>What this swing has struck already.</summary>
    private readonly HashSet<IHittable> _struck = [];

    /// <summary>How many updates the pose it is in has been held.</summary>
    private int _heldFor;

    /// <summary>Which of its poses it is in, from 0.</summary>
    public virtual int Pose { get; private set; }

    /// <inheritdoc/>
    public override bool InControl => false;

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        if (SwingOf(owner).InAir != true)
            owner.BeGivenSpeed(PixelVelocity.Zero);
    }

    /// <summary>Where a pose strikes for a player standing where <paramref name="owner"/> does, facing as they do.</summary>
    /// <param name="owner">The player.</param>
    /// <param name="pose">The pose, its box written for one facing right.</param>
    /// <returns>The box, in the room.</returns>
    public virtual PixelRect AreaOf(Player owner, SwingPoseData pose)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(pose);
        int x = owner.Position.X.Whole;
        return new PixelRect(owner.Facing == Facing.Right ? x + pose.X : x - pose.X - pose.Width, owner.Position.Y.Whole + pose.Y, pose.Width, pose.Height);
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        SwingData swing = SwingOf(owner);
        bool inAir = swing.InAir == true;
        if (swing.Poses.Count == 0)
            return inAir ? FallingState.Of(owner) : StandingState.Of(owner);
        SwingPoseData pose = swing.Poses[Pose];
        if (pose.Width > 0 && pose.Height > 0)
            Strike(owner, swing, pose);

        // One struck in the air moves as a fall does, and is over where it lands.
        if (inAir)
        {
            owner.SteerAndMoveInAir(owner.Moves(FallingMoves));
            owner.TurnAtTop();
            if (AirStance.FallAndLand(owner, this) is { } met && !ReferenceEquals(met, this))
                return met;
        }

        _heldFor++;
        if (_heldFor < pose.Updates)
            return null;
        _heldFor = 0;
        Pose++;
        if (Pose < swing.Poses.Count)
            return null;
        return inAir ? FallingState.Of(owner) : StandingState.Of(owner);
    }

    /// <summary>Strikes what can be hit in a pose's box and has not been struck by this swing.</summary>
    /// <param name="owner">The player.</param>
    /// <param name="swing">The swing.</param>
    /// <param name="pose">The pose it is in.</param>
    protected virtual void Strike(Player owner, SwingData swing, SwingPoseData pose)
    {
        var hit = new Hit(swing.Damage, HitSide.Player, [.. swing.Kinds.Select(kind => new HitKind(kind))])
        {
            Direction = new PixelOffset(Pixels.FromWhole(owner.Facing == Facing.Right ? 1 : -1), Pixels.Zero),
            Source = owner,
            Knockback = swing.Knockback is { } speed && swing.KnockbackUpdates is { } updates ? new HitKnockback(Pixels.FromNumber(speed), updates) : null,
        };
        bool landed = false;
        foreach ((IHittable target, _, HitResult result) in owner.Room.DeliverHit(hit, AreaOf(owner, pose), from: owner, skipping: _struck))
        {
            if (result != HitResult.Ignored)
                _struck.Add(target);
            landed |= result is HitResult.Hurt or HitResult.Destroyed;
        }

        if (landed && swing.InAir == true && swing.Bounce is { } bounce)
            owner.Rise(Pixels.FromNumber(bounce));
        if (landed && swing.StopUpdates is { } stop && stop > 0)
            owner.Room.StopBriefly(stop);
    }
}
