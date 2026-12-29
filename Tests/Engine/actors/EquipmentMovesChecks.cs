using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests.World;

namespace Engine.Tests.Actors;

/// <summary>Checks of move values that stand while the player can do something, and of the speed a slope gives and takes.</summary>
public sealed class EquipmentMovesChecks
{
    /// <summary>A room with a floor at pixel 64 on its left that falls away to the right, a pixel down for each across, to a floor at pixel 128.</summary>
    private static readonly string[] Hill =
    [
        "................", "................", "................", "................", "###\\............", "####\\...........", "#####\\..........", "######\\.........", "################",
    ];

    /// <summary>Running values a slope changes: no faster than the plain run on the level, and up to 5 down a slope.</summary>
    private static MoveValues Rolling(MoveValues plain) => new()
    {
        Acceleration = plain.Acceleration, TopSpeed = plain.TopSpeed, Deceleration = plain.Deceleration, SlopeAcceleration = 0.25, SlopeTopSpeed = 5,
    };

    /// <summary>The values a medium gives for what the player can do stand in place of the state's own while they can do it, and no longer.</summary>
    [Check]
    public void MoveValuesStandWhileThePlayerCanDoWhatTheyNeed()
    {
        using var world = new StandInWorld(Hill).StartAt(24, 64).Setup();
        MoveValues plain = world.Player.Moves(PlayerState.RunningMoves);
        var skating = new MoveValues { Acceleration = 0.5, TopSpeed = plain.TopSpeed + 2, Deceleration = 0.03125 };
        world.Player.Medium.MovesWith.Add(("skates", new() { [PlayerState.RunningMoves] = skating }));

        Expect.True(ReferenceEquals(plain, world.Player.Moves(PlayerState.RunningMoves)), "without the skates the run's own values stand");
        world.Player.Inventory.Collect("skates");
        Expect.True(ReferenceEquals(skating, world.Player.Moves(PlayerState.RunningMoves)));
        Expect.True(ReferenceEquals(world.Player.Medium.MovesFor(PlayerState.FallingMoves), world.Player.Moves(PlayerState.FallingMoves)), "a state it names no values for keeps its own");
        world.Player.Inventory.Switch("skates", false);
        Expect.True(ReferenceEquals(plain, world.Player.Moves(PlayerState.RunningMoves)), "switched off, the run's own stand again");
    }

    /// <summary>The fastest the player goes across on the hill's slope, running right down it.</summary>
    private static (double Fastest, bool MetSlope) RunDownTheHill(bool rolling)
    {
        using var world = new StandInWorld(Hill).StartAt(24, 64).Setup();
        MoveValues plain = world.Player.Moves(PlayerState.RunningMoves);
        if (rolling)
        {
            world.Player.Medium.MovesWith.Add(("skates", new() { [PlayerState.RunningMoves] = Rolling(plain) }));
            world.Player.Inventory.Collect("skates");
        }

        Expect.Equal(0, world.Player.GroundFallsToward());
        double fastest = 0;
        bool met = false;
        for (int update = 0; update < 120 && world.Player.Position.X.Whole < 110; update++)
        {
            world.Step(1, GameAction.Right);
            if (world.Player.GroundFallsToward() != 1)
                continue;
            met = true;
            fastest = Math.Max(fastest, world.Player.Velocity.X.ToNumber());
        }

        return (fastest, met);
    }

    /// <summary>Running down a slope by values a slope changes, the player gains speed past the run's top; by the plain values they do not.</summary>
    [Check]
    public void ValuesASlopeChangesGainSpeedGoingDownIt()
    {
        using var level = new StandInWorld(Hill).StartAt(24, 64).Setup();
        double top = level.Player.Moves(PlayerState.RunningMoves).TopSpeed;

        (double plain, bool plainMet) = RunDownTheHill(rolling: false);
        (double rolled, bool rolledMet) = RunDownTheHill(rolling: true);

        Expect.True(plainMet && rolledMet, "the player never stood on the slope");
        Expect.True(plain <= top, $"by the plain values they reached {plain}, past the top {top}");
        Expect.True(rolled > top, $"by values a slope changes they reached only {rolled}, the top being {top}");
    }

    /// <summary>Steered where they stand on a slope by values a slope changes, the player loses the slope's share going up it and gains it going down.</summary>
    [Check]
    public void ValuesASlopeChangesLoseSpeedGoingUpItAndGainItGoingDown()
    {
        using var world = new StandInWorld(Hill).StartAt(24, 64).Setup();
        MoveValues rolling = Rolling(world.Player.Moves(PlayerState.RunningMoves));
        for (int update = 0; world.Player.GroundFallsToward() != 1; update++)
        {
            world.Step(1, GameAction.Right);
            Expect.True(update < 120, "the player never stood on the slope");
        }

        Pixels top = rolling.Top;
        world.Player.Steering = Steering.Steered;
        world.Player.Velocity = world.Player.Velocity.WithX(-top);
        world.Player.Steer(rolling, Facing.Left);
        Expect.Equal(-(top - rolling.SlopeGain), world.Player.Velocity.X);

        world.Player.Velocity = world.Player.Velocity.WithX(top);
        world.Player.Steer(rolling, Facing.Right);
        Expect.Equal(top + rolling.SlopeGain, world.Player.Velocity.X);
    }
}
