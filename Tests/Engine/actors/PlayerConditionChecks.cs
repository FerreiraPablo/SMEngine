using Engine.Actors;
using Engine.Collision;
using Engine.Input;
using Engine.Shared;
using Engine.Tests.World;
using Engine.Values;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Engine.Tests.Actors;

/// <summary>Checks of the conditions the player is put in (<see cref="PlayerConditions"/>): what each takes, their time, and what gives them.</summary>
public sealed class PlayerConditionChecks
{
    /// <summary>A room forty tiles by six with nothing in it but a floor, whose top is at pixel 80.</summary>
    private static readonly string[] OpenRoom = [.. Enumerable.Repeat(new string('.', 40), 5), new string('#', 40)];

    /// <summary>The conditions the checks give the player.</summary>
    private static Dictionary<string, PlayerConditionData> Conditions() => new()
    {
        ["stunned"] = new PlayerConditionData { TakesControl = true },
        ["confused"] = new PlayerConditionData { Swaps = new() { ["left"] = "right", ["right"] = "left" } },
        ["lured"] = new PlayerConditionData { SteersToward = true },
        ["slowed"] = new PlayerConditionData { SpeedHalvings = 1 },
        ["blinded"] = new PlayerConditionData { Shows = "dark" },
    };

    /// <summary>A world with the player standing at 320 across, who may be put in the checks' conditions.</summary>
    private static StandInWorld World()
    {
        var world = new StandInWorld(OpenRoom).StartAt(320, 80).Setup();
        world.Player.Values.Conditions = Conditions();
        world.Step(3);
        return world;
    }

    /// <summary>One that takes control has the player's input ask nothing for its updates, and then is over.</summary>
    [Check]
    public void AConditionThatTakesControlHoldsForItsUpdatesAndIsThenOver()
    {
        using StandInWorld world = World();
        world.Player.Conditions.Begin("stunned", 10);
        Expect.True(world.Player.Conditions.Has("stunned"));
        Expect.Equal(10, world.Player.Conditions.UpdatesLeft("stunned"));

        world.Step(10, GameAction.Right);
        Expect.Equal(320, world.Player.Position.X.Whole);
        Expect.False(world.Player.Conditions.Has("stunned"));

        world.Step(10, GameAction.Right);
        Expect.True(world.Player.Position.X.Whole > 320, "with it over they move as they ask");
        Expect.Throws<InvalidOperationException>(() => world.Player.Conditions.Begin("unknown", 5));
    }

    /// <summary>One that swaps left and right has the player go the other way.</summary>
    [Check]
    public void AConditionThatSwapsLeftAndRightReversesTheSteering()
    {
        using StandInWorld world = World();
        world.Player.Conditions.Begin("confused", 30);
        world.Step(20, GameAction.Right);
        Expect.True(world.Player.Position.X.Whole < 320, $"they went to {world.Player.Position.X.Whole}");
    }

    /// <summary>One that steers toward a place has the player go that way whatever they hold.</summary>
    [Check]
    public void AConditionThatSteersTowardAPlaceTakesThePlayerThere()
    {
        using StandInWorld world = World();
        world.Player.Conditions.Begin("lured", 30, PixelPosition.FromWhole(100, 60));
        world.Step(20, GameAction.Right);
        Expect.True(world.Player.Position.X.Whole < 320, $"they went to {world.Player.Position.X.Whole}");
    }

    /// <summary>Several hold at once, each for its own time; one that halves their speed has them cover less ground.</summary>
    [Check]
    public void SeveralHoldAtOnceAndOneThatSlowsHalvesTheGroundCovered()
    {
        using StandInWorld plain = World();
        plain.Step(40, GameAction.Right);
        int covered = plain.Player.Position.X.Whole - 320;

        using StandInWorld world = World();
        world.Player.Conditions.Begin("slowed", 60);
        world.Player.Conditions.Begin("blinded", 5);
        world.Player.Conditions.Begin("blinded", 3);
        Expect.Equal(5, world.Player.Conditions.UpdatesLeft("blinded"));
        Expect.True(world.Player.Conditions.Active.SequenceEqual(["slowed", "blinded"]));
        Expect.True(world.Player.Conditions.Shown.SequenceEqual(["dark"]));

        world.Step(40, GameAction.Right);
        int slowed = world.Player.Position.X.Whole - 320;
        Expect.True(slowed > 0 && slowed <= covered / 2 + 1, $"slowed they covered {slowed} of {covered}");
        Expect.True(world.Player.Conditions.Active.SequenceEqual(["slowed"]));
    }

    /// <summary>A hit of a kind the player's values name puts them in its condition as it hurts them.</summary>
    [Check]
    public void AHitOfANamedKindPutsThePlayerInItsCondition()
    {
        using StandInWorld world = World();
        world.Player.Values.HitConditions = new() { ["sting"] = new HitConditionData { Condition = "stunned", Updates = 20 } };
        Collider part = EntityNode.ColliderOf(world.Player, ColliderRole.Hurtbox) ?? throw new CheckFailedException("no hurtbox");

        world.Player.TakeHit(new Hit(1, HitSide.Enemies, HitKind.Contact), part);
        Expect.False(world.Player.Conditions.Has("stunned"));
        world.Player.BeInvincibleFor(0);
        world.Player.TakeHit(new Hit(1, HitSide.Enemies, new HitKind("sting")), part);
        Expect.Equal(20, world.Player.Conditions.UpdatesLeft("stunned"));
    }

    /// <summary>A region keeps the player in its condition while their body is in it, and lets it go as they leave it.</summary>
    [Check]
    public void ARegionKeepsThePlayerInItsConditionWhileTheyAreInIt()
    {
        using var world = new StandInWorld(OpenRoom).StartAt(320, 80);
        ConditionRegion region = world.Place(new ConditionRegion { Name = "Spores", Size = new Vector2I(40, 60), Condition = "blinded" }, 300, 20);
        world.Setup();
        world.Player.Values.Conditions = Conditions();

        world.Step(3);
        Expect.True(region.Keeps);
        Expect.True(world.Player.Conditions.Has("blinded"));

        world.Step(60, GameAction.Right);
        Expect.False(world.Player.BodyRect.Overlaps(region.Area), "they have walked out of it");
        Expect.False(world.Player.Conditions.Has("blinded"));
    }

    /// <summary>What a thing of the room keeps is let go as the room is left; what has time left goes on.</summary>
    [Check]
    public void WhatIsKeptIsLetGoAsTheRoomIsLeftAndWhatHasTimeLeftGoesOn()
    {
        using StandInWorld world = World();
        world.Player.Conditions.Hold("blinded", world.Room);
        world.Player.Conditions.Begin("slowed", 100);

        world.Room.Teardown();

        Expect.True(world.Player.Conditions.Active.SequenceEqual(["slowed"]));
    }
}
