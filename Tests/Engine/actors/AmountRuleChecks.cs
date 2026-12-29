using Engine.Actors;
using Engine.Input;
using Engine.Tests.World;
using Engine.Values;
using Engine.World;

namespace Engine.Tests.Actors;

/// <summary>Checks of the rules by which the player's amounts drain and fill (<see cref="AmountRule"/>).</summary>
public sealed class AmountRuleChecks
{
    /// <summary>A room open from top to bottom but for its ground, whose top is at pixel 176.</summary>
    private static readonly string[] Rows = [.. Enumerable.Repeat("....................", 11), "####################"];

    /// <summary>The conditions the checks give the player.</summary>
    private static Dictionary<string, PlayerConditionData> Conditions => new() { ["choking"] = new PlayerConditionData { Shows = "choking" } };

    /// <summary>Air that drains under the liquid, one every second update, and comes back three an update above it.</summary>
    private static AmountRuleData Air() => new()
    {
        Amount = "air", DrainsWhen = new PlayerWhenData { Submerged = true }, Drain = 1, DrainEvery = 2, Fill = 3,
    };

    /// <summary>A world whose player holds ten of air, standing on the ground, with water whose surface is at <paramref name="surface"/>.</summary>
    private static StandInWorld World(int surface, AmountRuleData rule)
    {
        StandInWorld world = new StandInWorld(Rows).StartAt(40, 176);
        world.Assets.With("water.json", """{ "name": "water" }""");
        world.Place(new Liquid { Name = "Water", TypeFile = "water.json", LowSurface = surface, HighSurface = surface }, 0, 0);
        world.Setup();
        world.Player.Values.Conditions = Conditions;
        world.Player.Values.AmountRules = [rule];
        world.Player.Inventory.SetCapacity("air", 10);
        world.Player.Inventory.Fill("air");
        return world;
    }

    /// <summary>Under the liquid the amount drains at its interval; above it, it fills again, to no more than its capacity.</summary>
    [Check]
    public void AnAmountDrainsWhileItsRuleSaysAndFillsWhenItDoesNot()
    {
        using StandInWorld under = World(surface: 40, Air());
        under.Step(8);
        Expect.True(under.Player.HeadIsInLiquid);
        Expect.Equal(6, under.Player.Inventory.Amount("air"));

        using StandInWorld above = World(surface: 170, Air());
        above.Player.Inventory.Lose("air", 8);
        above.Step(1);
        Expect.False(above.Player.HeadIsInLiquid);
        Expect.Equal(5, above.Player.Inventory.Amount("air"));
        above.Step(5);
        Expect.Equal(10, above.Player.Inventory.Amount("air"));
    }

    /// <summary>While the player can do what the rule names, its other numbers stand.</summary>
    [Check]
    public void WhatThePlayerCanDoChangesTheRulesNumbers()
    {
        AmountRuleData air = Air();
        air.With = [new AmountRuleNumbersData { Needs = "gills", DrainEvery = 4 }];
        using StandInWorld world = World(surface: 40, air);
        world.Player.Inventory.Collect("gills");
        world.Step(8);
        Expect.Equal(8, world.Player.Inventory.Amount("air"));
    }

    /// <summary>
    /// With none left to drain, the player takes the rule's hit at its interval and is kept in its condition; and both
    /// stop once it no longer drains.
    /// </summary>
    [Check]
    public void WithNoneLeftThePlayerIsHitAndKeptInTheRulesCondition()
    {
        AmountRuleData air = Air();
        (air.EmptyHit, air.EmptyCondition) = (new AmountEmptyHitData { Damage = 7, Kinds = ["drowning"], Every = 3 }, "choking");
        using StandInWorld world = World(surface: 40, air);
        world.Player.Values.InvincibleUpdates = 0;
        world.Player.Inventory.Lose("air", 9);
        int energy = world.Player.Inventory.Amount(Inventory.Energy);

        world.Step(2);
        Expect.Equal(0, world.Player.Inventory.Amount("air"));
        Expect.False(world.Player.Conditions.Has("choking"), "the update that takes the last is not yet one of having none");
        Expect.Equal(energy, world.Player.Inventory.Amount(Inventory.Energy));

        world.Step(3);
        Expect.True(world.Player.Conditions.Has("choking"));
        Expect.Equal(energy - 7, world.Player.Inventory.Amount(Inventory.Energy));

        air.DrainsWhen = new PlayerWhenData { Can = "nothing they can do" };
        world.Step(1);
        Expect.False(world.Player.Conditions.Has("choking"));
        Expect.Equal(3, world.Player.Inventory.Amount("air"));
    }
}
