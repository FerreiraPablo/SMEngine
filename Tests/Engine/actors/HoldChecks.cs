using Engine.Actors;
using Engine.Actors.Components;
using Engine.Input;
using Engine.Shared;
using Engine.Tests.World;

namespace Engine.Tests.Actors;

/// <summary>Checks of a hold on the player: taking, keeping, the struggle, the drain, and letting go when its holder cannot hold.</summary>
public sealed class HoldChecks
{
    private static readonly string[] OpenRoom = ["................", "................", "................", "................", "................", "################"];

    private static readonly GameInput Nothing = new([], []);

    private static StandInWorld WorldWith(out HoldingEnemy holder, Hold hold)
    {
        var world = new StandInWorld(OpenRoom).StartAt(40, 80);
        world.Assets.With("holder.json", """{ "health": 50, "contact_damage": 0 }""");
        holder = world.Place(new HoldingEnemy(hold) { Name = "Holder", DataFile = "holder.json" }, 200, 40);
        world.Setup();
        return world;
    }

    [Check]
    public void AHoldTakesThePlayerKeepsThemWhereItMeansToAndLetsThemGo()
    {
        var hold = new Hold();
        using var world = WorldWith(out _, hold);
        int letGo = 0;
        hold.LetGoOf += () => letGo++;

        hold.Take(world.Player);
        Expect.True(hold.Holds);
        Expect.True(world.Player.State is HeldState);
        hold.Keep(PixelPosition.FromWhole(120, 60));
        Expect.Equal(PixelPosition.FromWhole(120, 60), world.Player.Position);
        Expect.Throws<InvalidOperationException>(() => hold.Take(world.Player));

        hold.LetGo();
        Expect.False(hold.Holds);
        Expect.False(world.Player.State is HeldState);
        hold.LetGo();
        Expect.Equal(1, letGo);
    }

    /// <summary>
    /// One taken as they were goes on in what they were doing as they are let go, and is left as they are where
    /// something else has since let them out of the hold.
    /// </summary>
    [Check]
    public void OneTakenAsTheyWereIsGivenControlBackOnlyWhileStillHeld()
    {
        var hold = new Hold();
        using var world = WorldWith(out _, hold);
        PlayerState before = world.Player.State;

        hold.TakeAsTheyAre(world.Player, shownStill: true);
        Expect.True(world.Player.State is HeldState);
        hold.LetGo();
        Expect.True(ReferenceEquals(before, world.Player.State));

        hold.TakeAsTheyAre(world.Player, shownStill: true);
        world.Player.Release();
        PlayerState since = world.Player.State;
        hold.LetGo();
        Expect.True(ReferenceEquals(since, world.Player.State));
        Expect.False(hold.Holds);
    }

    [Check]
    public void AStruggleOfEnoughPressesBreaksAHoldThatCanBeStruggledOutOf()
    {
        var hold = new Hold { StrugglesToBreak = 3 };
        using var world = WorldWith(out _, hold);
        hold.Take(world.Player);
        var press = new GameInput([GameAction.Left], [GameAction.Left]);

        Expect.True(hold.Step(Nothing));
        Expect.True(hold.Step(press));
        Expect.True(hold.Step(new GameInput([GameAction.Left], [])));
        Expect.True(hold.Step(press));
        Expect.False(hold.Step(press));
        Expect.False(world.Player.State is HeldState);
    }

    [Check]
    public void AHoldThatDrainsSapsThePlayerAtItsInterval()
    {
        var hold = new Hold { Drain = new Hit(5, HitSide.Enemies, HitKind.Contact), DrainEvery = 4 };
        using var world = WorldWith(out _, hold);
        hold.Take(world.Player);
        int before = world.Player.Inventory.Amount(Inventory.Energy);
        for (int update = 0; update < 3; update++)
            hold.Step(Nothing);
        Expect.Equal(before, world.Player.Inventory.Amount(Inventory.Energy));
        hold.Step(Nothing);
        Expect.True(world.Player.Inventory.Amount(Inventory.Energy) < before, "the fourth update of the hold drains");
    }

    [Check]
    public void AnEnemysHoldIsLetGoAsItDiesAndAsItIsFrozen()
    {
        var hold = new Hold();
        using var world = WorldWith(out HoldingEnemy holder, hold);
        hold.Take(world.Player);
        holder.BeginStatus(Enemy.Frozen, 100);
        Expect.False(hold.Holds);

        hold.Take(world.Player);
        holder.Die();
        Expect.False(hold.Holds);
        Expect.False(world.Player.State is HeldState);
    }

    /// <summary>A hold that names its struggle's actions counts a new press of those alone.</summary>
    [Check]
    public void AHoldThatNamesItsStruggleCountsOnlyThoseActions()
    {
        var hold = new Hold { StrugglesToBreak = 2, StruggleActions = [GameAction.Jump] };
        using var world = WorldWith(out _, hold);
        hold.Take(world.Player);

        Expect.True(hold.Step(new GameInput([GameAction.Left], [GameAction.Left])));
        Expect.True(hold.Step(new GameInput([GameAction.Left], [GameAction.Left])));
        Expect.True(hold.Holds, "the four ways are no struggle against it");
        Expect.True(hold.Step(new GameInput([GameAction.Jump], [GameAction.Jump])));
        Expect.False(hold.Step(new GameInput([GameAction.Jump], [GameAction.Jump])));
    }

    /// <summary>
    /// Held by two, the player struggles against one at a time, the first that took them, and is given control back
    /// only as the last lets go.
    /// </summary>
    [Check]
    public void HeldBySeveralThePlayerStrugglesAgainstOneAtATimeAndIsFreeAsTheLastLetsGo()
    {
        var first = new Hold { StrugglesToBreak = 2 };
        var second = new Hold { StrugglesToBreak = 1 };
        using var world = WorldWith(out _, first);
        first.Take(world.Player);
        second.Take(world.Player);
        Expect.Equal(2, world.Player.HoldsOnThem);
        var press = new GameInput([GameAction.Left], [GameAction.Left]);

        Expect.True(first.Step(press));
        Expect.True(second.Step(press), "the press counted against the first is none against the second");
        Expect.False(first.Step(press));
        Expect.True(world.Player.State is HeldState, "the second still has them");
        Expect.False(second.Step(press));
        Expect.False(world.Player.State is HeldState);
        Expect.Equal(0, world.Player.HoldsOnThem);
    }

    /// <summary>A room object's hold is let go as the object is taken out of the room.</summary>
    [Check]
    public void ARoomObjectsHoldIsLetGoAsItLeavesTheRoom()
    {
        var hold = new Hold();
        using var world = new StandInWorld(OpenRoom).StartAt(40, 80);
        HoldingObject cell = world.Place(new HoldingObject(hold) { Name = "Cell" }, 200, 40);
        world.Setup();
        hold.Take(world.Player);
        Expect.True(world.Player.State is HeldState);

        world.Room.Remove(cell);
        world.Step(1);

        Expect.False(hold.Holds);
        Expect.False(world.Player.State is HeldState);
    }

    /// <summary>Every hold is let go as the player leaves the room it took them in.</summary>
    [Check]
    public void EveryHoldIsLetGoAsTheRoomIsLeft()
    {
        var hold = new Hold();
        using var world = WorldWith(out _, hold);
        hold.Take(world.Player);

        world.Room.Teardown();

        Expect.False(hold.Holds);
        Expect.Equal(0, world.Player.HoldsOnThem);
    }
}

/// <summary>A stand-in room object that keeps a hold on the player.</summary>
public partial class HoldingObject : Engine.World.RoomObject
{
    /// <summary>A stand-in room object whose hold is <paramref name="hold"/>.</summary>
    public HoldingObject(Hold hold) => NewHold(hold);

    /// <summary>For the engine, which makes nodes with no arguments.</summary>
    public HoldingObject()
        : this(new Hold())
    {
    }
}

/// <summary>A stand-in enemy that keeps a hold on the player.</summary>
public partial class HoldingEnemy : StandInEnemy
{
    /// <summary>A stand-in enemy whose hold is <paramref name="hold"/>.</summary>
    public HoldingEnemy(Hold hold) => NewHold(hold);

    /// <summary>For the engine, which makes nodes with no arguments.</summary>
    public HoldingEnemy()
        : this(new Hold())
    {
    }
}
