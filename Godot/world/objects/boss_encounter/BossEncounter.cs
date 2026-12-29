using Engine.Actors;
using Engine.Actors.Components;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Engine.World.Objects;

/// <summary>
/// What is special about a boss fight, kept apart from the boss. When the player enters its region it wakes the
/// boss; when the boss is gone, or has recorded its fight won while it stays (<c>Boss.RecordWon</c>), it records the defeat. It asks for no music: the music of a fight and of its
/// end is the boss's own to ask for. It does
/// not touch the room's barriers: they hold themselves shut on a condition about this fight's fact. The boss itself
/// knows nothing of any of this.
/// </summary>
[ModOverridable]
public partial class BossEncounter : RoomObject
{
    /// <summary>The boss.</summary>
    [Export]
    public virtual NodePath Boss { get; set; } = new();

    /// <summary>
    /// The width and height of the region that starts the fight, in pixels; its top-left is where the encounter stands.
    /// One that gives none has the size of the camera's view.
    /// </summary>
    [Export]
    public virtual Vector2I Size { get; set; }

    /// <summary>The boss's name in the room, by which the room says it is gone; empty where the fight was won before.</summary>
    private string _bossName = "";

    /// <summary>How far the fight has come; none before the encounter is in a room.</summary>
    private StateMachine<BossEncounter>? _stage;

    /// <summary>Whether the fight has started: the player has come into the region since the room was set up, and so woken the boss.</summary>
    public virtual bool HasStarted => _stage?.Current is Fought or Won { WasFought: true };

    /// <summary>Whether the fight is over: the boss is destroyed, now or in an earlier visit that progress remembers.</summary>
    public virtual bool IsFinished => _stage?.Current is Won;

    /// <summary>The region that starts the fight.</summary>
    public virtual PixelRect Area => Size == Vector2I.Zero
        ? new(Position.X.Whole, Position.Y.Whole, Room.Camera.Width, Room.Camera.Height)
        : new(Position.X.Whole, Position.Y.Whole, Size.X, Size.Y);

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        if (RememberedAs.Length == 0)
            throw new InvalidOperationException($"The boss encounter \"{Name}\" has no name to be remembered by.");
        _stage = new StateMachine<BossEncounter>(this, IsRemembered ? new Won(wasFought: false) : new Waiting());
        Node? boss = GetNodeOrNull(Boss);
        if (boss is null)
        {
            // A fight already won has no boss: the boss is present only while the fight's fact is not recorded.
            if (!IsFinished)
                throw new InvalidOperationException($"The boss encounter \"{Name}\" names no boss that exists.");
            return;
        }

        if (boss is not Enemy enemy)
            throw new InvalidOperationException($"The boss encounter \"{Name}\" names \"{boss.Name}\", which is not an enemy.");
        _bossName = enemy.Name;
        enemy.Sleep();
    }

    /// <inheritdoc/>
    protected override void OnStep() => _stage?.Step();

    /// <summary>The fight has not begun: the boss sleeps until the player comes into the region.</summary>
    private sealed class Waiting : State<BossEncounter>
    {
        /// <inheritdoc/>
        public override State<BossEncounter> Step(BossEncounter owner)
        {
            if (!owner.Area.Overlaps(owner.Room.Player.BodyRect))
                return this;
            if (owner.GetNodeOrNull(owner.Boss) is Enemy boss)
                boss.Wake();
            return new Fought();
        }
    }

    /// <summary>The fight is on, until the room says the boss is gone.</summary>
    private sealed class Fought : State<BossEncounter>
    {
        /// <inheritdoc/>
        public override State<BossEncounter> Step(BossEncounter owner)
        {
            if (!owner.Room.IsGone(owner._bossName))
                return this;
            owner.Remember();
            owner.Room.MarkGone(owner.Name);
            return new Won(wasFought: true);
        }
    }

    /// <summary>The fight is over.</summary>
    /// <param name="wasFought">Whether it was fought in this visit, and not won in an earlier one.</param>
    private sealed class Won(bool wasFought) : State<BossEncounter>
    {
        /// <summary>Whether it was fought in this visit.</summary>
        public bool WasFought => wasFought;

        /// <inheritdoc/>
        public override State<BossEncounter> Step(BossEncounter owner) => this;
    }
}
