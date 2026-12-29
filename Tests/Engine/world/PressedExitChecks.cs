using Engine.Input;
using Engine.World;
using Godot;

namespace Engine.Tests.World;

/// <summary>Checks of an exit entered by a press (<see cref="RoomExit.EnteredBy"/>).</summary>
public sealed class PressedExitChecks
{
    /// <summary>An open room with a floor whose top is at pixel 80.</summary>
    private static readonly string[] OpenRoom = [.. Enumerable.Repeat(new string('.', 32), 5), new string('#', 32)];

    /// <summary>A door behind the room, 32 pixels wide from 84 across, that leads back to itself.</summary>
    private static RoomExit Door(string enteredBy) =>
        new() { Name = "Door", Size = new Vector2I(32, 40), EnteredBy = enteredBy, LeadsToRoom = "Room", LeadsToExit = "Door" };

    /// <summary>Standing in it enters nothing; the press of its action does.</summary>
    [Check]
    public void AnExitEnteredByAPressIsEnteredOnlyAtThePressOfItsAction()
    {
        using var world = new StandInWorld(OpenRoom).StartAt(100, 80);
        RoomExit door = world.Place(Door(GameAction.Up.Name), 84, 40);
        world.Setup();

        world.Step(5);
        Expect.Equal(null, world.Room.ExitEntered);
        world.Press(GameAction.Jump);
        Expect.Equal(null, world.Room.ExitEntered);
        world.StepUntilLanded();

        world.Press(GameAction.Up);
        Expect.True(ReferenceEquals(door, world.Room.ExitEntered));
    }

    /// <summary>The press of its action away from it enters nothing, and neither does one in the air over it.</summary>
    [Check]
    public void APressAwayFromItOrInTheAirEntersNothing()
    {
        using var world = new StandInWorld(OpenRoom).StartAt(300, 80);
        world.Place(Door(GameAction.Up.Name), 84, 40);
        world.Setup();
        world.Step(5);
        world.Press(GameAction.Up);
        Expect.Equal(null, world.Room.ExitEntered);

        using var inAir = new StandInWorld(OpenRoom).StartAt(100, 60);
        inAir.Place(Door(GameAction.Up.Name), 84, 20);
        inAir.Setup();
        inAir.Press(GameAction.Up);
        Expect.Equal(null, inAir.Room.ExitEntered);
    }

    /// <summary>It is no way out by touch, and no wall to what the room's ways out stop.</summary>
    [Check]
    public void AnExitEnteredByAPressIsNoWayOutToWhatWalksIntoIt()
    {
        using var world = new StandInWorld(OpenRoom).StartAt(40, 80);
        RoomExit door = world.Place(Door(GameAction.Up.Name), 84, 40);
        world.Setup();

        world.Step(60, GameAction.Right);

        Expect.Equal(null, world.Room.ExitEntered);
        Expect.True(world.Player.Position.X.Whole > door.Area.Right, "they walk on through it");
        Expect.False(world.Room.HasExitOver(door.Area));
    }
}
