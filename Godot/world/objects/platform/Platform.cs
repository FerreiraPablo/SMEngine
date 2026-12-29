using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Engine.World.Objects;

/// <summary>
/// A platform: a solid that moves along a line and takes whoever stands on it along. What sets it off is a setting:
/// nothing at all, a time passing, the player coming near, being stood on, or being told. It goes to the far end of its
/// line at one pace, may rest there, and comes home at that pace or another, and may rest there before it goes again.
/// It has no health and nothing hits it: one that is hit, frozen or destroyed is an enemy.
/// </summary>
/// <remarks>
/// Its solid is its collider of that role. A lift that shuttles is one set off at once that rests at each end; a
/// crusher is one set off by the player coming near that goes fast and comes home slowly; a platform that sinks under
/// weight is one set off by being stood on that comes home when it is left (<see cref="ReturnsWhenLeft"/>). Told
/// "start" it sets off from whichever end it waits at, whatever else sets it off. It carries its rider in its own
/// turn: taking its turn with the enemies (<see cref="RoomObject.TurnsWithEnemies"/>), before the player has moved, what
/// it gives is part of the player's own move of that update; otherwise the player is moved at once.
/// </remarks>
[ModOverridable]
public partial class Platform : RoomObject, ITriggerTarget
{
    /// <summary>What sets a platform moving.</summary>
    public enum Beginning
    {
        /// <summary>Nothing: it moves at once.</summary>
        AtOnce,

        /// <summary>A set number of updates passing.</summary>
        AfterUpdates,

        /// <summary>The player coming within a set distance across.</summary>
        PlayerNear,

        /// <summary>The player standing on it.</summary>
        StoodOn,

        /// <summary>Being told "start", and nothing else.</summary>
        Told,
    }

    /// <summary>The word that sets it off.</summary>
    public const string Start = "start";

    /// <summary>What sets it moving.</summary>
    [Export]
    public virtual Beginning Begins { get; set; }

    /// <summary>For one set off by time, how many updates pass; for one that waits for the player, how near they must come, in pixels across.</summary>
    [Export]
    public virtual int BeginsAt { get; set; }

    /// <summary>How far, and which way, the far end of its line lies from its home, in pixels.</summary>
    [Export]
    public virtual Vector2I Travels { get; set; } = new(0, -32);

    /// <summary>How fast it goes, in pixels an update.</summary>
    [Export]
    public virtual double Speed { get; set; } = 1;

    /// <summary>How fast it comes home, in pixels an update; at the pace it goes, where this is nothing.</summary>
    [Export]
    public virtual double ReturnSpeed { get; set; }

    /// <summary>How many updates it rests at the far end before coming home; negative to stay there until told.</summary>
    [Export]
    public virtual int RestsAtFarEnd { get; set; } = -1;

    /// <summary>How many updates it rests at its home before it waits to be set off again; negative to stay there until told.</summary>
    [Export]
    public virtual int RestsAtHome { get; set; } = -1;

    /// <summary>Whether, on its way out or at the far end, it comes home as soon as no one stands on it.</summary>
    [Export]
    public virtual bool ReturnsWhenLeft { get; set; }

    /// <summary>How many pixels over its top a rider's feet may be while they still stand on it (<see cref="Riders.IsRidden"/>).</summary>
    [Export]
    public virtual int RiderReach { get; set; }

    /// <summary>What it is doing; none before it is in a room.</summary>
    private StateMachine<Platform>? _stage;

    /// <summary>Whether it is at the far end of its line, resting there or staying.</summary>
    public virtual bool IsAtFarEnd => _stage?.Current is AtFarEnd;

    /// <summary>The end of its line it was placed at.</summary>
    private PixelPosition _home;

    /// <summary>Whether the player stands on it.</summary>
    public virtual bool IsRidden => Riders.IsRidden(Solid, Room.Player, RiderReach);

    /// <summary>What it is stood on by; a platform with no solid collider is an error.</summary>
    protected virtual Collider Solid => EntityNode.ColliderOf(this, ColliderRole.Solid)
        ?? throw new InvalidOperationException($"The platform \"{Name}\" has no solid collider to be stood on.");

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _home = Position;
        _stage = new StateMachine<Platform>(this, new Waiting(this));
    }

    /// <summary>Told a word by a trigger of the room, a rule or another thing of it.</summary>
    /// <param name="what">The word; one it does not know is an error.</param>
    public virtual void Triggered(string what)
    {
        if (what != Start)
            throw new InvalidOperationException($"The platform \"{Name}\" is told to \"{what}\", which it does not know.");
        if (_stage?.Current is Waiting or RestingAtHome)
            _stage.ChangeTo(new Going());
        else if (_stage?.Current is AtFarEnd)
            _stage.ChangeTo(new Returning());
    }

    /// <inheritdoc/>
    protected override void OnStep() => _stage?.Step();

    /// <summary>A rest at an end of its line: a count of updates, or one it stays in, going no further.</summary>
    /// <param name="updates">How many updates it lasts; less than nothing for one it stays in.</param>
    private struct Rest(int updates)
    {
        /// <summary>Whether it is one it stays in.</summary>
        private readonly bool _stays = updates < 0;

        /// <summary>The updates left of it.</summary>
        private Countdown _wait = Countdown.Of(Math.Max(updates, 0));

        /// <summary>Counts it down by one update, where it is not one stayed in, and returns whether it is over.</summary>
        /// <returns>True once it is over; never for one stayed in.</returns>
        public bool Rested()
        {
            if (_stays)
                return false;
            _wait = _wait.Stepped();
            return _wait.IsOver;
        }
    }

    /// <summary>Waiting at its home to be set off, counting from when it began to wait where it is set off by time.</summary>
    /// <param name="owner">The platform, whose settings say how long.</param>
    private sealed class Waiting(Platform owner) : State<Platform>
    {
        /// <summary>The updates left before one set off by time goes.</summary>
        private Countdown _wait = Countdown.Of(owner.Begins == Beginning.AfterUpdates ? owner.BeginsAt : 0);

        /// <inheritdoc/>
        public override State<Platform> Step(Platform owner)
        {
            bool waited = false;
            if (owner.Begins == Beginning.AfterUpdates)
            {
                _wait = _wait.Stepped();
                waited = _wait.IsOver;
            }

            return owner.IsSetOff(waited) ? new Going() : this;
        }
    }

    /// <summary>Going to the far end of its line.</summary>
    private sealed class Going : State<Platform>
    {
        /// <inheritdoc/>
        public override State<Platform> Step(Platform owner)
        {
            if (owner.ReturnsWhenLeft && !owner.IsRidden)
                return new Returning();
            return owner.MoveToward(owner._home + PixelOffset.FromWhole(owner.Travels.X, owner.Travels.Y), Pixels.FromNumber(owner.Speed))
                ? new AtFarEnd(owner.RestsAtFarEnd)
                : this;
        }
    }

    /// <summary>At the far end of its line.</summary>
    /// <param name="updates">How many updates it rests there; less than nothing to stay until told.</param>
    private sealed class AtFarEnd(int updates) : State<Platform>
    {
        private Rest _rest = new(updates);

        /// <inheritdoc/>
        public override State<Platform> Step(Platform owner) =>
            (owner.ReturnsWhenLeft ? !owner.IsRidden : _rest.Rested()) ? new Returning() : this;
    }

    /// <summary>Coming home.</summary>
    private sealed class Returning : State<Platform>
    {
        /// <inheritdoc/>
        public override State<Platform> Step(Platform owner)
        {
            if (owner.ReturnsWhenLeft && owner.Begins == Beginning.StoodOn && owner.IsRidden)
                return new Going();
            return owner.MoveToward(owner._home, Pixels.FromNumber(owner.ReturnSpeed > 0 ? owner.ReturnSpeed : owner.Speed))
                ? new RestingAtHome(owner.RestsAtHome)
                : this;
        }
    }

    /// <summary>At its home, resting before it waits again.</summary>
    /// <param name="updates">How many updates it rests there; less than nothing to stay until told.</param>
    private sealed class RestingAtHome(int updates) : State<Platform>
    {
        private Rest _rest = new(updates);

        /// <inheritdoc/>
        public override State<Platform> Step(Platform owner) => _rest.Rested() ? new Waiting(owner) : this;
    }

    /// <summary>Whether what sets it off has come.</summary>
    /// <param name="waited">Whether, for one set off by time, its updates have passed.</param>
    /// <returns>True once it has.</returns>
    protected virtual bool IsSetOff(bool waited)
    {
        switch (Begins)
        {
            case Beginning.AtOnce:
                return true;
            case Beginning.AfterUpdates:
                return waited;
            case Beginning.PlayerNear:
                return Math.Abs(Room.Player.Position.X.Whole - Position.X.Whole) < BeginsAt;
            case Beginning.StoodOn:
                return IsRidden;
            case Beginning.Told:
                return false;
            default:
                throw new InvalidOperationException($"A platform has no beginning {Begins}.");
        }
    }

    /// <summary>
    /// Moves it one update's way toward <paramref name="goal"/> and returns whether it has arrived. Whoever stood on it
    /// before it moved goes with it by the whole pixels it moved.
    /// </summary>
    /// <param name="goal">Where it is going.</param>
    /// <param name="pace">How fast it goes, an update.</param>
    /// <returns>True once it has arrived.</returns>
    protected virtual bool MoveToward(PixelPosition goal, Pixels pace)
    {
        bool ridden = IsRidden;
        PixelPosition before = Position;
        PixelOffset left = goal - Position;
        PixelOffset by = Heading.Of(left).Velocity(pace).OverOneUpdate;
        bool arrives = left.X.Abs() <= by.X.Abs() && left.Y.Abs() <= by.Y.Abs();
        Position = arrives ? goal : Position + by;
        if (ridden)
            Riders.Carry(Room.Player, PixelOffset.FromWhole(Position.X.Whole - before.X.Whole, Position.Y.Whole - before.Y.Whole));
        ShowPosition();
        return arrives;
    }
}
