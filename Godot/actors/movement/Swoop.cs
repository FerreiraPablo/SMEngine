using Engine.Actors.Components;
using Engine.Collision;
using Engine.Shared;

namespace Engine.Actors.Movement;

/// <summary>
/// Diving from a perch and climbing back: the mover waits on its perch until it is launched, dives the way it faces
/// until it has gone its depth or met the ground, then climbs, still going across, until it is as high as its perch
/// was or meets a ceiling, and is perched again there.
/// </summary>
public sealed class Swoop
{
    /// <summary>How far it goes down each update of its dive.</summary>
    public Pixels DiveSpeed { get; set; } = Pixels.FromWhole(3);

    /// <summary>How far it goes up each update of its climb.</summary>
    public Pixels ClimbSpeed { get; set; } = Pixels.FromWhole(2);

    /// <summary>How far it goes across each update, diving and climbing.</summary>
    public Pixels AcrossSpeed { get; set; } = Pixels.FromWhole(2);

    /// <summary>How far below its perch the dive bottoms out, in pixels, where no ground stops it sooner.</summary>
    public int Depth { get; set; } = 96;

    /// <summary>How its moves are tried; null for the way the game gives its enemies.</summary>
    public MoveOptions? Options { get; set; }

    /// <summary>What it is doing; none until it is first launched or moved, while it is perched.</summary>
    private StateMachine<IMoves>? _stage;

    /// <summary>What its move of this update is reported as.</summary>
    private MoveReport _report;

    /// <summary>Its stages, which are those of the one mover it moves.</summary>
    /// <param name="mover">The mover.</param>
    private StateMachine<IMoves> StageOf(IMoves mover) => _stage ??= new StateMachine<IMoves>(mover, new Perched());

    /// <summary>Whether it is waiting on its perch to be launched.</summary>
    public bool IsPerched => _stage is null || _stage.Current is Perched;

    /// <summary>Starts a dive from where <paramref name="mover"/> is, the way it faces. One already swooping goes on as it was.</summary>
    public void Launch(IMoves mover)
    {
        StateMachine<IMoves> stage = StageOf(mover);
        if (stage.Current is Perched)
            stage.ChangeTo(new Diving(this, mover.Position.Y));
    }

    /// <summary>
    /// Moves <paramref name="mover"/> for one update. The ground that ends a dive is reported as a floor, a wall as a
    /// wall, and coming to perch again as finished.
    /// </summary>
    public MoveReport Step(IMoves mover)
    {
        _report = MoveReport.Nothing;
        StageOf(mover).Step();
        return _report;
    }

    /// <summary>Waiting on its perch to be launched.</summary>
    private sealed class Perched : State<IMoves>
    {
        /// <inheritdoc/>
        public override State<IMoves> Step(IMoves owner) => this;
    }

    /// <summary>Going down and across, until it has gone its depth or met the ground.</summary>
    /// <param name="swoop">The swoop, whose settings it dives by.</param>
    /// <param name="perch">How high its perch was.</param>
    private sealed class Diving(Swoop swoop, Pixels perch) : State<IMoves>
    {
        /// <inheritdoc/>
        public override State<IMoves> Step(IMoves owner)
        {
            bool hitWall = Moving.Across(owner, owner.Facing.Toward(swoop.AcrossSpeed), swoop.Options).Blocked;
            bool hitFloor = Moving.Down(owner, swoop.DiveSpeed, swoop.Options).Blocked;
            swoop._report = new MoveReport(hitWall, hitFloor, false, false, false);
            return hitFloor || owner.Position.Y.Whole - perch.Whole >= swoop.Depth ? new Climbing(swoop, perch) : this;
        }
    }

    /// <summary>Going back up and across, until it is as high as its perch was or meets a ceiling.</summary>
    /// <param name="swoop">The swoop, whose settings it climbs by.</param>
    /// <param name="perch">How high its perch was.</param>
    private sealed class Climbing(Swoop swoop, Pixels perch) : State<IMoves>
    {
        /// <inheritdoc/>
        public override State<IMoves> Step(IMoves owner)
        {
            bool hitWall = Moving.Across(owner, owner.Facing.Toward(swoop.AcrossSpeed), swoop.Options).Blocked;
            Pixels left = owner.Position.Y - perch;
            bool hitCeiling = Moving.Down(owner, -(left < swoop.ClimbSpeed ? left : swoop.ClimbSpeed), swoop.Options).Blocked;
            bool perched = hitCeiling || owner.Position.Y <= perch;
            swoop._report = new MoveReport(hitWall, false, hitCeiling, false, perched);
            return perched ? new Perched() : this;
        }
    }
}
