using Engine.Actors.Components;
using Engine.Collision;
using Engine.Configuration;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Engine.Actors;

public abstract partial class Player
{
    /// <summary>The most a dash's speed gets to now, by the player's values and what they can do.</summary>
    public virtual Pixels DashCapNow => Pixels.FromNumber(Values.DashBoostNeeds.Length > 0 && Inventory.Can(Values.DashBoostNeeds) ? Values.BoostedDashCap : Values.DashCap);

    /// <summary>Whether the player's dash is at its full speed.</summary>
    public virtual bool DashIsFull => !DashSpeed.IsZero && DashSpeed >= DashCapNow;

    /// <summary>The updates left for which a stored dash is kept.</summary>
    private Countdown _dashStored;

    /// <summary>Whether the player has a dash stored, to be launched by.</summary>
    public virtual bool HasStoredDash => _dashStored.IsRunning;

    /// <summary>
    /// Stores the player's dash, where it is at its full speed and their values let them store one
    /// (<see cref="PlayerValues.StoredDashUpdates"/>): it is kept for that long, whatever becomes of the dash itself.
    /// </summary>
    /// <returns>Whether it was stored.</returns>
    public virtual bool StoreDash()
    {
        if (Values.StoredDashUpdates is not { } updates || updates <= 0 || !DashIsFull)
            return false;
        _dashStored = Countdown.Of(updates);
        return true;
    }

    /// <summary>Spends the dash the player has stored.</summary>
    /// <returns>Whether there was one.</returns>
    public virtual bool SpendStoredDash()
    {
        bool had = HasStoredDash;
        _dashStored = Countdown.Over;
        return had;
    }

    /// <summary>
    /// What the input asks of a player who can store a dash, plainly: running with their dash at its full speed, down
    /// pressed stores it, and the state is then asked itself; on the ground with one stored, the jump pressed spends
    /// it and launches them (<see cref="LaunchedState"/>), ahead where the way ahead is held without up, and
    /// otherwise straight up. Null where it asks neither.
    /// </summary>
    /// <param name="current">The state the player is in.</param>
    /// <returns>The state asked for; null for none.</returns>
    protected virtual PlayerState? StoredDashAsked(PlayerState current)
    {
        if (Values.StoredDashUpdates is not { } updates || updates <= 0 || IsInputLockedFromState)
            return null;
        if (current is RunningState && _input.WasPressed(GameAction.Down))
        {
            StoreDash();
            return null;
        }

        if (!HasStoredDash || !JumpPressed || current is not (StandingState or CrouchingState or RunningState))
            return null;
        SpendStoredDash();
        return _input.IsHeld(ActionAhead) && !_input.IsHeld(GameAction.Up)
            ? LaunchedState.Of(this, Facing == Facing.Right ? 1 : -1, 0)
            : LaunchedState.Of(this, 0, -1);
    }

    /// <summary>Adds the dash's speed into the player's own speed, the way that speed already goes, and leaves no dash.</summary>
    public virtual void FoldDash()
    {
        if (DashSpeed.IsZero)
            return;
        Velocity = Velocity.WithX(SpeedAcross);
        DashSpeed = Pixels.Zero;
    }

    /// <summary>
    /// Builds or keeps the player's dash for one update. While <paramref name="building"/>, which a state says when
    /// the player is running freely with the dash action held, the dash gains speed up to its cap and becomes
    /// momentum. Otherwise a dash that became momentum is kept, and one that did not is lost.
    /// </summary>
    /// <param name="building">Whether the dash may gain on this update.</param>
    public virtual void StepDash(bool building)
    {
        // A dash that becomes momentum on this update does so before anything else of the step, and what the step does
        // more (OnDashStepped) goes by it: the boost's count starts afresh before it is read.
        bool builds = building && Values.DashAction.Length > 0;
        if (builds && !HasMomentum)
        {
            HasMomentum = true;
            OnMomentumBegan();
        }

        OnDashStepped();
        if (!builds)
        {
            if (!HasMomentum)
                DashSpeed = Pixels.Zero;
            else if (Values.DashEndsWhenLetGo == true && !DashIsHeld)
                LoseMomentum();
            return;
        }

        Pixels cap = DashCapNow;
        DashSpeed = Readings.IsAtCap(DashSpeed, cap) ? cap : DashSpeed + Pixels.FromNumber(Values.DashAcceleration);
    }

    /// <summary>Whether the dash action is held; a game may hold it for the player.</summary>
    public virtual bool DashIsHeld => Values.DashAction.Length > 0 && _input.IsHeld(new GameAction(Values.DashAction));

    /// <summary>
    /// Leaves the player a dash's speed outright, their momentum as it was: for something of a game's that carries
    /// them at a speed of its own and, broken off, leaves that speed to carry them on as a dash's does.
    /// </summary>
    /// <param name="speed">The dash's speed as a size, in pixels an update; less than nothing is an error.</param>
    public virtual void BeGivenDash(Pixels speed)
    {
        if (speed.IsNegative)
            throw new ArgumentOutOfRangeException(nameof(speed), speed, "A dash's speed is a size, and the way the player goes gives it its way.");
        DashSpeed = speed;
    }

    /// <summary>Ends the player's momentum and their dash with it.</summary>
    public virtual void LoseMomentum()
    {
        DashSpeed = Pixels.Zero;
        EndMomentum();
    }

    /// <summary>Ends the player's momentum and their dash with it as a block that takes momentum has them (<see cref="OnMomentumTakenByBlock"/>).</summary>
    protected virtual void LoseMomentumToBlock()
    {
        DashSpeed = Pixels.Zero;
        bool had = HasMomentum;
        HasMomentum = false;
        OnMomentumTakenByBlock(had);
    }

    /// <summary>
    /// Called as a block that takes momentum (<see cref="BlockType.StopsMomentum"/>) has the player, whether they had
    /// momentum or not (<paramref name="hadMomentum"/>): by default as any other loss of momentum. A game whose blocks
    /// end it by a way of their own, leaving out what its other endings of it do, says so here.
    /// </summary>
    /// <param name="hadMomentum">Whether they had momentum.</param>
    protected virtual void OnMomentumTakenByBlock(bool hadMomentum)
    {
        if (hadMomentum)
            OnMomentumLost();
    }

    /// <summary>
    /// How much of <paramref name="own"/>, the player's own speed across, a block that takes momentum
    /// (<see cref="BlockType.StopsMomentum"/>) leaves them on an update they are in it: plainly none.
    /// </summary>
    /// <param name="own">Their own speed across.</param>
    /// <returns>How much of it they keep.</returns>
    protected virtual Pixels SpeedKeptWhereMomentumIsTaken(Pixels own) => Pixels.Zero;

    /// <summary>
    /// Ends the player's momentum and leaves the dash's speed as it is: it still carries them until something that
    /// keeps a dash only with momentum next looks at it.
    /// </summary>
    public virtual void EndMomentum()
    {
        if (!HasMomentum)
            return;
        HasMomentum = false;
        OnMomentumLost();
    }

    /// <summary>
    /// Called as a state steps the player's dash (<see cref="StepDash"/>), before the step, building or not, and after
    /// a dash that becomes momentum on this update has begun it: on every update whose movement is one that a dash
    /// carries on through. A game whose player's dash at full pace
    /// does something more for as long as they move so says it here.
    /// </summary>
    protected virtual void OnDashStepped()
    {
    }

    /// <summary>Called as a dash becomes momentum.</summary>
    protected virtual void OnMomentumBegan()
    {
    }

    /// <summary>Called as the player's momentum is lost.</summary>
    protected virtual void OnMomentumLost()
    {
    }
}
