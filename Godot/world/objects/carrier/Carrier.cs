using Engine.Actors;
using Engine.Actors.Components;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Engine.World.Objects;

/// <summary>
/// Something that carries the player: a lift, a platform that takes them across, a vehicle. It takes the player when
/// they stand in its area, at once or when they ask, holds them at a place on itself, moves along a line at a pace,
/// and at the line's end lets them go or hands them to a way out. Left at its far end, it carries them back the
/// next time.
/// </summary>
/// <remarks>
/// A carrier that hands the player to a way out starts a ride that outlasts the room (<see cref="CarriedRide"/>), by
/// the name its <see cref="Ride"/> gives: the carrier of that name in the room reached begins at the far end of its
/// own line with the player on it, comes to its home, and lets them go there.
/// </remarks>
[ModOverridable]
public partial class Carrier : RoomObject
{
    /// <summary>How a carrier comes to take the player.</summary>
    public enum Taking
    {
        /// <summary>As soon as they stand in its area.</summary>
        StoodOn,

        /// <summary>When they stand in its area and press what it is asked by (<see cref="AskedBy"/>).</summary>
        Asked,
    }

    /// <summary>The size of the area the player stands in to be taken, in pixels, about its place.</summary>
    [Export]
    public virtual Vector2I Size { get; set; } = new(32, 16);

    /// <summary>How it comes to take the player.</summary>
    [Export]
    public virtual Taking Takes { get; set; } = Taking.StoodOn;

    /// <summary>The action that asks it, by its name, where it takes the player when asked.</summary>
    [Export]
    public virtual string AskedBy { get; set; } = "up";

    /// <summary>Where the player's place is held, from the carrier's own, in pixels.</summary>
    [Export]
    public virtual Vector2I HoldsAt { get; set; }

    /// <summary>Its line: where its far end lies from its home, in pixels.</summary>
    [Export]
    public virtual Vector2I Travels { get; set; } = new(0, -64);

    /// <summary>How far it goes each update, in pixels.</summary>
    [Export]
    public virtual double Speed { get; set; } = 1;

    /// <summary>The way out it hands the player to at its line's far end; empty for one that lets them go there.</summary>
    [Export]
    public virtual NodePath Exit { get; set; } = new();

    /// <summary>The name of the ride it shares with the carrier in the room its way out leads to; empty for one that begins and ends no ride.</summary>
    [Export]
    public virtual string Ride { get; set; } = "";

    /// <summary>What it is doing: waiting or carrying; none before it is in a room.</summary>
    private StateMachine<Carrier>? _stage;

    /// <summary>Whether it is carrying the player along its line, and not waiting at an end of it.</summary>
    public virtual bool IsCarrying => _stage?.Current is Carrying;

    /// <summary>Whether it stands at its line's far end, and not at its home.</summary>
    public virtual bool IsAtFarEnd { get; private set; }

    /// <summary>The end of its line it began at.</summary>
    private PixelPosition _home;

    /// <summary>The area the player stands in to be taken.</summary>
    public virtual PixelRect Area => new(Position.X.Whole - Size.X / 2, Position.Y.Whole - Size.Y / 2, Size.X, Size.Y);

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _home = Position;
        IsAtFarEnd = false;
        if (Ride.Length == 0 || !Room.Rides.Arrives(Ride))
        {
            _stage = new StateMachine<Carrier>(this, new Waiting());
            return;
        }

        // The ride ends here: it begins at its far end with the player on it, and comes home.
        Position = FarEnd;
        IsAtFarEnd = true;
        _stage = new StateMachine<Carrier>(this, Carrying.Taking(this, Room.Player));
    }

    /// <inheritdoc/>
    protected override void OnStep() => _stage?.Step();

    /// <summary>Waiting, at its home or at its line's far end, for the player to stand in its area, and to ask where it is asked.</summary>
    private sealed class Waiting : State<Carrier>
    {
        /// <inheritdoc/>
        public override State<Carrier> Step(Carrier owner)
        {
            Player player = owner.Room.Player;
            bool asked = owner.Takes == Carrier.Taking.StoodOn || player.Input.WasPressed(new GameAction(owner.AskedBy));
            return asked && player.State.InControl && player.IsOnGround && player.Reaches(owner.Area) ? Carrying.Taking(owner, player) : this;
        }
    }

    /// <summary>Carrying the player along its line to an end of it.</summary>
    /// <param name="goal">The end it is on its way to.</param>
    private sealed class Carrying(PixelPosition goal) : State<Carrier>
    {
        /// <summary>Has a carrier take the player (<see cref="Take"/>) and gives the carrying of them to the other end of its line.</summary>
        /// <param name="owner">The carrier.</param>
        /// <param name="player">The player.</param>
        public static Carrying Taking(Carrier owner, Player player)
        {
            owner.Take(player);
            return new Carrying(owner.IsAtFarEnd ? owner._home : owner.FarEnd);
        }

        /// <inheritdoc/>
        public override State<Carrier> Step(Carrier owner)
        {
            Player player = owner.Room.Player;
            PixelOffset left = goal - owner.Position;
            PixelOffset by = Heading.Of(left).Velocity(Pixels.FromNumber(owner.Speed)).OverOneUpdate;
            bool arrives = left.X.Abs() <= by.X.Abs() && left.Y.Abs() <= by.Y.Abs();
            owner.Position = arrives ? goal : owner.Position + by;
            player.BeMovedTo(owner.Position + PixelOffset.FromWhole(owner.HoldsAt.X, owner.HoldsAt.Y));
            owner.ShowPosition();
            if (!arrives)
                return this;
            owner.IsAtFarEnd = !owner.IsAtFarEnd;
            if (owner.IsAtFarEnd && !owner.Exit.IsEmpty)
            {
                if (owner.Ride.Length > 0)
                    owner.Room.Rides.Leave(owner.Ride);
                owner.Room.EnterExit(owner.GetNode<RoomExit>(owner.Exit));
                return new Waiting();
            }

            player.Release();
            return new Waiting();
        }
    }

    /// <summary>Where its line's far end is.</summary>
    protected virtual PixelPosition FarEnd => _home + PixelOffset.FromWhole(Travels.X, Travels.Y);

    /// <summary>Takes hold of the player, who is held until it is at the other end of its line.</summary>
    /// <param name="player">The player.</param>
    protected virtual void Take(Player player)
    {
        player.Hold();
        player.BeMovedTo(Position + PixelOffset.FromWhole(HoldsAt.X, HoldsAt.Y));
    }
}
