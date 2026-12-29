using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Input;
using Engine.Shared;
using Engine.Tests.World;
using Engine.World;

namespace Engine.Tests.Actors;

/// <summary>Checks of a tether on the player (<see cref="Tether"/>): the limit their moves are stopped at, and what ends it.</summary>
public sealed class TetherChecks
{
    /// <summary>An open room with a floor whose top is at pixel 80.</summary>
    private static readonly string[] OpenRoom = [.. Enumerable.Repeat(new string('.', 32), 5), new string('#', 32)];

    /// <summary>A world whose player stands at (200, 80), with an enemy that keeps <paramref name="tether"/> at (400, 40).</summary>
    private static StandInWorld WorldWith(out TetheringEnemy holder, Tether tether)
    {
        var world = new StandInWorld(OpenRoom).StartAt(200, 80);
        world.Assets.With("holder.json", """{ "health": 50, "contact_damage": 0 }""");
        holder = world.Place(new TetheringEnemy(tether) { Name = "Holder", DataFile = "holder.json" }, 400, 40);
        world.Setup();
        return world;
    }

    /// <summary>The player moves freely within the tether's reach of its anchor and is stopped at its edge, either way and upward, until it is ended.</summary>
    [Check]
    public void ATiedPlayerIsStoppedAtTheTethersReachUntilItIsEnded()
    {
        var tether = new Tether { ReachAcross = 20, ReachDown = 8 };
        using var world = WorldWith(out _, tether);
        world.StepUntilLanded();
        PixelPosition anchor = world.Player.Position;
        int ended = 0;
        tether.Ended += () => ended++;

        tether.Tie(world.Player, anchor);
        Expect.Equal(1, world.Player.TethersOnThem);
        world.Step(10, GameAction.Right);
        Expect.True(world.Player.Position.X.Whole > anchor.X.Whole, "within its reach they move freely");
        world.Step(120, GameAction.Right);
        Expect.Equal(anchor.X.Whole + 19, world.Player.Position.X.Whole);
        world.Step(240, GameAction.Left);
        Expect.Equal(anchor.X.Whole - 19, world.Player.Position.X.Whole);

        // A jump is stopped at its reach upward as by a ceiling.
        int highest = anchor.Y.Whole;
        world.Press(GameAction.Jump);
        for (int update = 0; update < 60; update++)
        {
            world.Step(1, GameAction.Jump);
            highest = Math.Min(highest, world.Player.Position.Y.Whole);
        }

        Expect.Equal(anchor.Y.Whole - 7, highest);

        tether.End();
        tether.End();
        Expect.Equal(1, ended);
        Expect.Equal(0, world.Player.TethersOnThem);
        world.StepUntilLanded();
        world.Step(240, GameAction.Right);
        Expect.True(world.Player.Position.X.Whole > anchor.X.Whole + 19, "untied, they go on");
    }

    /// <summary>A move stopped by the tether says so, and one the room stops sooner does not.</summary>
    [Check]
    public void AMoveStoppedByTheTetherSaysSo()
    {
        var tether = new Tether { ReachAcross = 20, ReachDown = 200 };
        using var world = WorldWith(out _, tether);
        world.StepUntilLanded();
        tether.Tie(world.Player, world.Player.Position);

        MoveResult within = world.Player.MoveBodyAcross(Pixels.FromWhole(5), world.Player.BodyMoves);
        Expect.False(within.Blocked);
        MoveResult stopped = world.Player.MoveBodyAcross(Pixels.FromWhole(50), world.Player.BodyMoves);
        Expect.True(stopped.Blocked);
        Expect.True(stopped.StoppedByTether);
        Expect.Equal(Pixels.FromWhole(14), stopped.Moved);
        MoveResult floor = world.Player.MoveBodyDown(Pixels.FromWhole(5), world.Player.BodyMoves);
        Expect.True(floor.Blocked);
        Expect.False(floor.StoppedByTether);
    }

    /// <summary>An anchor that follows a thing moves the limit with it; a player left beyond it moves toward it freely and not from it.</summary>
    [Check]
    public void TheLimitFollowsAnAnchorThatFollowsAThing()
    {
        var tether = new Tether { ReachAcross = 20, ReachDown = 200 };
        using var world = WorldWith(out _, tether);
        world.StepUntilLanded();
        PixelPosition followed = world.Player.Position;
        tether.Tie(world.Player, () => followed);
        int start = world.Player.Position.X.Whole;

        followed = PixelPosition.FromWhole(start + 100, followed.Y.Whole);
        Expect.Equal(start + 81, tether.Limit.Left);
        Expect.Equal(Pixels.Zero, world.Player.MoveBodyAcross(Pixels.FromWhole(-5), world.Player.BodyMoves).Moved);
        Expect.Equal(start, world.Player.Position.X.Whole);
        Expect.False(world.Player.MoveBodyAcross(Pixels.FromWhole(5), world.Player.BodyMoves).Blocked);
        Expect.Equal(start + 5, world.Player.Position.X.Whole);
    }

    /// <summary>An enemy's tether is ended by a hit on the enemy of a kind that severs it, and by no other.</summary>
    [Check]
    public void AHitOfAKindThatSeversItEndsAnEnemysTether()
    {
        var tether = new Tether { ReachAcross = 20, ReachDown = 20, CutBy = ["blade"] };
        using var world = WorldWith(out TetheringEnemy holder, tether);
        tether.Tie(world.Player, () => holder.Position);
        Collider part = EntityNode.ColliderOf(holder, ColliderRole.Hurtbox) ?? throw new CheckFailedException("no hurtbox");

        holder.TakeHit(new Hit(1, HitSide.Player, new HitKind("shot")), part);
        Expect.True(tether.Ties);
        holder.TakeHit(new Hit(1, HitSide.Player, new HitKind("blade")), part);
        Expect.False(tether.Ties);
        Expect.False(holder.IsDead);
    }

    /// <summary>An enemy's tether is ended as the enemy dies, and as it leaves the room; every tether as the player leaves the room.</summary>
    [Check]
    public void ATetherEndsWithItsHolderAndWithTheRoom()
    {
        var tether = new Tether { ReachAcross = 20, ReachDown = 20 };
        using var world = WorldWith(out TetheringEnemy holder, tether);
        Collider part = EntityNode.ColliderOf(holder, ColliderRole.Hurtbox) ?? throw new CheckFailedException("no hurtbox");

        tether.Tie(world.Player, () => holder.Position);
        holder.TakeHit(new Hit(1000, HitSide.Player, new HitKind("shot")), part);
        world.Step(1);
        Expect.True(holder.IsDead);
        Expect.False(tether.Ties);

        var other = new Tether { ReachAcross = 20, ReachDown = 20 };
        other.Tie(world.Player, world.Player.Position);
        world.Room.Teardown();
        Expect.False(other.Ties);
        Expect.Equal(0, world.Player.TethersOnThem);
    }

    /// <summary>A chain drawn by the tether has its links spread between the anchor and the player.</summary>
    [Check]
    public void ATetherPlacesAChainsLinksBetweenItsTwoEnds()
    {
        var tether = new Tether { ReachAcross = 200, ReachDown = 200, TiedAt = PixelOffset.FromWhole(0, -10) };
        using var world = WorldWith(out _, tether);
        world.StepUntilLanded();
        PixelPosition player = world.Player.Position;
        tether.Tie(world.Player, PixelPosition.FromWhole(player.X.Whole + 40, player.Y.Whole - 50));
        var chain = new Chain(3, tether);

        tether.Place(chain.Links);
        Expect.Equal(PixelPosition.FromWhole(player.X.Whole + 30, player.Y.Whole - 40), chain.Links[0].Position);
        Expect.Equal(PixelPosition.FromWhole(player.X.Whole + 10, player.Y.Whole - 20), chain.Links[2].Position);
    }
}

/// <summary>A stand-in enemy that keeps a tether on the player.</summary>
public partial class TetheringEnemy : StandInEnemy
{
    /// <summary>A stand-in enemy whose tether is <paramref name="tether"/>.</summary>
    public TetheringEnemy(Tether tether) => NewTether(tether);

    /// <summary>For the engine, which makes nodes with no arguments.</summary>
    public TetheringEnemy()
        : this(new Tether { ReachAcross = 1, ReachDown = 1 })
    {
    }
}
