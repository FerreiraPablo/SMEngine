using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests.World;
using Engine.Values;

namespace Engine.Tests.Actors;

/// <summary>Checks of the player's swing (<see cref="SwingingState"/>): its hitbox by pose, its knockback and the brief stop of play as it lands.</summary>
public sealed class MeleeChecks
{
    /// <summary>A room sixteen tiles by six with nothing in it but a floor, whose top is at pixel 80.</summary>
    private static readonly string[] OpenRoom = [.. Enumerable.Repeat(new string('.', 16), 5), new string('#', 16)];

    /// <summary>A world with the player at 96 and an enemy of 100 health at 120, the player given <paramref name="swing"/>.</summary>
    private static StandInWorld World(SwingData swing, out StandInEnemy enemy)
    {
        var world = new StandInWorld(OpenRoom).StartAt(96, 80);
        world.Assets.With("enemy.json", """{ "health": 100, "contact_damage": 10 }""");
        enemy = world.Place(new StandInEnemy { Name = "Enemy", DataFile = "enemy.json" }, 120, 72);
        world.Setup();
        world.Player.Values.Swing = swing;
        return world;
    }

    /// <summary>A swing of two poses: a wind-up that strikes nothing, then a blow in a box ahead.</summary>
    private static SwingData Swing(double? knockback = null, int? knockbackUpdates = null, int? stop = null) => new()
    {
        Action = GameAction.Attack.Name, Damage = 20, Kinds = ["blade"], Knockback = knockback, KnockbackUpdates = knockbackUpdates, StopUpdates = stop,
        Poses = [new SwingPoseData { Updates = 2 }, new SwingPoseData { Updates = 4, X = 0, Y = -40, Width = 40, Height = 80 }],
    };

    /// <summary>How many updates pass until the player is no longer swinging.</summary>
    private static int UpdatesUntilSwingEnds(StandInWorld world)
    {
        int updates = 0;
        while (world.Player.State is SwingingState)
        {
            world.Step(1);
            updates++;
            Expect.True(updates < 60, "the swing does not end");
        }

        return updates;
    }

    /// <summary>A player with no swing does not swing; with one, the press swings, and the blow lands in the pose that has a box, once.</summary>
    [Check]
    public void ASwingStrikesInThePoseThatHasABoxAndOnce()
    {
        using var plain = new StandInWorld(OpenRoom).StartAt(96, 80).Setup();
        plain.Step(3);
        plain.Press(GameAction.Attack);
        Expect.False(plain.Player.State is SwingingState);

        using StandInWorld world = World(Swing(), out StandInEnemy enemy);
        world.Step(3);
        world.Press(GameAction.Attack);
        Expect.True(world.Player.State is SwingingState, $"the state is {world.Player.State.GetType().Name}");
        Expect.Equal(100, enemy.Health.Current);

        UpdatesUntilSwingEnds(world);
        Expect.Equal(80, enemy.Health.Current);
        Expect.True(world.Player.State is StandingState, $"the state is {world.Player.State.GetType().Name}");
    }

    /// <summary>A swing that faces away from the enemy strikes nothing: its box lies ahead of the player.</summary>
    [Check]
    public void TheBoxLiesAheadOfThePlayer()
    {
        using StandInWorld world = World(Swing(), out StandInEnemy enemy);
        world.Step(3);
        world.Player.Facing = Engine.Shared.Facing.Left;
        world.Press(GameAction.Attack);
        UpdatesUntilSwingEnds(world);

        Expect.Equal(100, enemy.Health.Current);
    }

    /// <summary>A swing that pushes pushes what it hurts the way the player faces, for its updates.</summary>
    [Check]
    public void WhatASwingHurtsIsPushedBack()
    {
        using StandInWorld world = World(Swing(knockback: 2, knockbackUpdates: 4), out StandInEnemy enemy);
        world.Step(3);
        int before = enemy.Position.X.Whole;
        world.Press(GameAction.Attack);
        UpdatesUntilSwingEnds(world);
        world.Step(10);

        Expect.Equal(80, enemy.Health.Current);
        Expect.Equal(before + 8, enemy.Position.X.Whole);
        Expect.False(enemy.IsKnockedBack);
    }

    /// <summary>A swing that stops play as it lands holds the player and the enemy for its updates, and then goes on: it ends that many updates later.</summary>
    [Check]
    public void PlayStopsBrieflyAsASwingLands()
    {
        using StandInWorld without = World(Swing(), out _);
        without.Step(3);
        without.Press(GameAction.Attack);
        int plain = UpdatesUntilSwingEnds(without);

        using StandInWorld with = World(Swing(stop: 5), out StandInEnemy enemy);
        with.Step(3);
        with.Press(GameAction.Attack);
        int stopped = 0, updates = 0;
        while (with.Player.State is SwingingState)
        {
            with.Step(1);
            updates++;
            if (with.Room.IsStoppedBriefly)
                stopped++;
            Expect.True(updates < 60, "the swing does not end");
        }

        Expect.Equal(plain + 5, updates);
        Expect.True(stopped > 0);
        Expect.Equal(80, enemy.Health.Current);
        Expect.False(with.Room.IsStoppedBriefly);
    }

    /// <summary>Of two swings on one action, the one asked by a tap is struck as a short press is let go, and the one asked by holding once the action has been held its updates.</summary>
    [Check]
    public void ATapAndAHoldOfOneActionAskForDifferentSwings()
    {
        static Dictionary<string, SwingData> Both()
        {
            SwingData light = Swing(), heavy = Swing();
            (light.Damage, light.Asked, light.HeldUpdates) = (5, SwingAsk.Tapped, 6);
            (heavy.Damage, heavy.Asked, heavy.HeldUpdates) = (30, SwingAsk.Held, 6);
            return new() { ["light"] = light, ["heavy"] = heavy };
        }

        using StandInWorld tapper = World(Swing(), out StandInEnemy tapped);
        (tapper.Player.Values.Swing, tapper.Player.Values.Swings) = (null, Both());
        tapper.Step(3);
        tapper.Press(GameAction.Attack);
        Expect.False(tapper.Player.State is SwingingState, "nothing is struck at the press itself");
        tapper.Step(1);
        Expect.True(tapper.Player.State is SwingingState, "the tap is struck as it is let go");
        UpdatesUntilSwingEnds(tapper);
        Expect.Equal(95, tapped.Health.Current);

        using StandInWorld holder = World(Swing(), out StandInEnemy held);
        (holder.Player.Values.Swing, holder.Player.Values.Swings) = (null, Both());
        holder.Step(3);
        holder.Press(GameAction.Attack);
        holder.Step(4, GameAction.Attack);
        Expect.False(holder.Player.State is SwingingState, "held for five updates, nothing is struck yet");
        holder.Step(1, GameAction.Attack);
        Expect.True(holder.Player.State is SwingingState, "held for six, the heavy one is");
        UpdatesUntilSwingEnds(holder);
        holder.Step(2);
        Expect.False(holder.Player.State is SwingingState, "letting go of a long press is no tap");
        Expect.Equal(70, held.Health.Current);
    }

    /// <summary>
    /// A swing struck in the air is asked for only in the air, the player falls on through it, and they are sent upward
    /// as it hurts something; one struck standing is not asked for in the air.
    /// </summary>
    [Check]
    public void ASwingInTheAirIsStruckFallingAndBouncesOffWhatItHurts()
    {
        string[] tall = [.. Enumerable.Repeat(new string('.', 16), 9), new string('#', 16)];
        SwingData down = new()
        {
            Action = GameAction.Attack.Name, Damage = 20, Kinds = ["blade"], InAir = true, Bounce = 4,
            Poses = [new SwingPoseData { Updates = 40, X = -10, Y = 0, Width = 20, Height = 40 }],
        };

        using var world = new StandInWorld(tall).StartAt(96, 60);
        world.Assets.With("enemy.json", """{ "health": 100, "contact_damage": 0 }""");
        StandInEnemy enemy = world.Place(new StandInEnemy { Name = "Enemy", DataFile = "enemy.json" }, 96, 136);
        world.Setup();
        (world.Player.Values.Swing, world.Player.Values.Swings) = (Swing(), new() { ["down"] = down });
        world.Step(2);
        int from = world.Player.Position.Y.Whole;

        world.Press(GameAction.Attack);
        Expect.True(world.Player.State is SwingingState swinging && swinging.SwingOf(world.Player) == down, $"the state is {world.Player.State.GetType().Name}");
        for (int update = 0; enemy.Health.Current == 100; update++)
        {
            world.Step(1);
            Expect.True(update < 60, "the swing never lands");
            Expect.True(world.Player.State is SwingingState, "the swing ended before it landed");
        }

        Expect.True(world.Player.Position.Y.Whole > from, "they fell on through it");
        Expect.Equal(80, enemy.Health.Current);
        Expect.True(world.Player.IsRising, "they are sent upward off what it hurt");

        using var grounded = new StandInWorld(tall).StartAt(96, 144).Setup();
        grounded.Player.Values.Swings = new() { ["down"] = down };
        grounded.Step(3);
        grounded.Press(GameAction.Attack);
        Expect.False(grounded.Player.State is SwingingState, "on the ground it is not asked for");
    }
}
