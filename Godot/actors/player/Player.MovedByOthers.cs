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
    /// <summary>
    /// Has what clings to the player halve their speed across so many times, in place of however many it was; none
    /// frees them of it.
    /// </summary>
    /// <param name="times">How many times their speed across is halved.</param>
    public virtual void BeSlowed(int times)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(times);
        SpeedHalvings = times;
    }

    /// <summary>
    /// Puts the player where something that holds, carries or pushes them has them be, with no terrain asked. What moves
    /// them against their will moves them by this and the members after it, and writes nothing of theirs.
    /// </summary>
    /// <param name="at">Where they are put.</param>
    public virtual void BeMovedTo(PixelPosition at) => Position = at;

    /// <summary>Moves the player by as much as something that holds, carries or pushes them moves them, with no terrain asked.</summary>
    /// <param name="by">How far they are moved.</param>
    public virtual void BeMovedBy(PixelOffset by) => Position += by;

    /// <summary>
    /// Puts the player somewhere (<see cref="BeMovedTo"/>) and has the view take them to have stood there across, so
    /// that it does not follow the move as one of their own.
    /// </summary>
    /// <param name="at">Where they are put.</param>
    public virtual void BeMovedAcrossUnfollowed(PixelPosition at)
    {
        Position = at;
        Room.Camera.TakePlayerToHaveStoodAtX(at.X.Whole);
    }

    /// <summary>
    /// Puts the player somewhere (<see cref="BeMovedTo"/>) and has the view take them to have stood there up and down,
    /// so that it does not follow the move as one of their own.
    /// </summary>
    /// <param name="at">Where they are put.</param>
    public virtual void BeMovedDownUnfollowed(PixelPosition at)
    {
        Position = at;
        Room.Camera.TakePlayerToHaveStoodAtY(at.Y.Whole);
    }

    /// <summary>Takes all the player's speed from them, as something that has hold of them does.</summary>
    public virtual void BeStopped() => BeGivenSpeed(PixelVelocity.Zero);

    /// <summary>Takes the player's speed up or down from them and leaves their speed across.</summary>
    public virtual void BeStoppedUpOrDown() => BeGivenSpeed(new PixelVelocity(Velocity.X, Pixels.Zero));

    /// <summary>Turns the player's speed up or down the other way, as much as it was.</summary>
    public virtual void BeTurnedBackUpOrDown() => BeGivenSpeed(Velocity.WithY(-Velocity.Y));

    /// <summary>
    /// Cuts the player's speed up or down to so many whole pixels an update, the way it goes and its part of a pixel
    /// kept.
    /// </summary>
    /// <param name="whole">The whole pixels an update it is cut to.</param>
    public virtual void BeSlowedUpOrDownTo(int whole)
    {
        Pixels speed = Velocity.Y.Abs();
        BeGivenSpeed(Velocity.WithY(Velocity.Y.IsNegative ? -speed.WithWhole(whole) : speed.WithWhole(whole)));
    }

    /// <summary>Turns the player to face a way, as something that takes hold of them does.</summary>
    /// <param name="way">The way they are turned to face.</param>
    public virtual void BeTurnedToFace(Facing way) => Facing = way;

    /// <summary>Has the player aim at nothing but what is ahead of them.</summary>
    public virtual void LetAimGo() => Aim = Aim.Forward;

    /// <summary>
    /// Takes energy from the player outright: no equipment lessens it, they are not knocked back and not made
    /// invincible. For what has worked out itself how much it takes (<see cref="Sap"/> for a hit's).
    /// </summary>
    /// <param name="energy">How much is taken.</param>
    public virtual void Drain(int energy) => Inventory.Lose(Inventory.Energy, energy);

    /// <summary>Gives the player back some of an amount they carry, as something that heals them does.</summary>
    /// <param name="amount">The amount's name.</param>
    /// <param name="by">How much of it is given.</param>
    public virtual void Restore(string amount, int by) => Inventory.Add(amount, by);

    /// <summary>Gives the player back all they can carry of an amount.</summary>
    /// <param name="amount">The amount's name.</param>
    public virtual void RestoreAll(string amount) => Inventory.Fill(amount);
}
