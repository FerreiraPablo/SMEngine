using Engine.Mods;
using Engine.Shared;
using Engine.World;

namespace Engine.Actors;

/// <summary>
/// Dodging: a short burst straight ahead, at the speed and for the updates the player's values give
/// (<see cref="Engine.Values.PlayerValues.DodgeSpeed"/>, <see cref="Engine.Values.PlayerValues.DodgeUpdates"/>), out of
/// their control and with no gravity, during which no hit lands on them (<see cref="IUntouchable"/>). Where their
/// values give it a hit (<see cref="Engine.Values.PlayerValues.DodgeHit"/>), their body delivers it to each thing it
/// passes through, once. It ends when its time is up or something stops it; then they fall from rest, which on a floor
/// is to stand, and may not dodge again until the wait their values give is over
/// (<see cref="Engine.Values.PlayerValues.DodgeWaitUpdates"/>).
/// </summary>
[ModOverridable]
public partial class DodgingState : PlayerState, IUntouchable
{
    /// <summary>The way it goes: 1 for right, -1 for left.</summary>
    private readonly int _across;

    /// <summary>A dodge.</summary>
    /// <param name="across">The way it goes: 1 for right, -1 for left.</param>
    public DodgingState(int across) => _across = across;

    /// <summary>How many updates it has moved.</summary>
    private int _moved;

    /// <summary>What this dodge's hit has landed on already.</summary>
    private readonly HashSet<IHittable> _struck = [];

    /// <summary>Delivers the dodge's hit, where it has one, to what the body is on and has not been struck by this dodge.</summary>
    /// <param name="owner">The player, where this update's move has left them.</param>
    protected virtual void Strike(Player owner)
    {
        if (owner.Values.DodgeHit is not { } data)
            return;
        var hit = new Hit(data.Damage, HitSide.Player, [.. data.Kinds.Select(kind => new HitKind(kind))])
        {
            Direction = new PixelOffset(Pixels.FromWhole(_across), Pixels.Zero),
            Source = owner,
            Knockback = data.Knockback is { } speed && data.KnockbackUpdates is { } updates ? new HitKnockback(Pixels.FromNumber(speed), updates) : null,
        };
        foreach ((IHittable target, _, HitResult result) in owner.Room.DeliverHit(hit, owner.BodyRect, from: owner, skipping: _struck))
        {
            if (result != HitResult.Ignored)
                _struck.Add(target);
        }
    }

    /// <inheritdoc/>
    public override bool InControl => false;

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <inheritdoc/>
    public override void Enter(Player owner) => owner.BeGivenSpeed(PixelVelocity.Zero);

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        bool blocked = owner.MoveAcrossBy(Pixels.FromNumber(owner.Values.DodgeSpeed ?? 0) * _across).Blocked;
        _moved++;
        Strike(owner);
        if (!blocked && _moved < (owner.Values.DodgeUpdates ?? 0))
            return null;
        owner.FallFromRest();
        return FallingState.Of(owner);
    }
}
