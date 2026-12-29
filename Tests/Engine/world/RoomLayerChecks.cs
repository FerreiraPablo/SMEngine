using Engine.Collision;
using Engine.Shared;
using Engine.Tests.Actors;
using Engine.Tests.Content;
using Engine.World;

namespace Engine.Tests.World;

/// <summary>Checks of a room's layers (<see cref="RoomLayer"/>): things and patches of terrain switched together during play.</summary>
public sealed class RoomLayerChecks
{
    /// <summary>A room with a floor whose top is at pixel 80, and a solid tile in its top left corner, which the stand-in layout's patch opens.</summary>
    private static readonly string[] CorneredRoom = ["#" + new string('.', 31), .. Enumerable.Repeat(new string('.', 32), 4), new string('#', 32)];

    /// <summary>The top left tile of the room.</summary>
    private static readonly PixelRect Corner = new(0, 0, 16, 16);

    /// <summary>A world whose room has the layer "night": an owl, and the corner opened; on at "dusk" and off at "dawn".</summary>
    /// <param name="when">The condition the layer begins on by; null for one that begins off.</param>
    private static StandInWorld Nighted(Condition? when = null)
    {
        var world = new StandInWorld(CorneredRoom).StartAt(100, 80);
        world.Room.Layers.Add(new RoomLayer { ResourceName = "night", When = when, Patches = ["top left opened"], OnAt = "dusk", OffAt = "dawn" });
        world.Room.PlaceInLayer("night", "Owl", () => new StandInEnemy { Name = "Owl", Position = PixelPosition.FromWhole(200, 40) });
        return world;
    }

    /// <summary>Whether the room's corner is solid.</summary>
    private static bool CornerIsSolid(StandInWorld world) => world.Room.Terrain.IsSolidIn(Corner, SlopeTreatment.Wall);

    /// <summary>A layer that is off has none of its things or patches; told its word, the room has them as the update ends, and loses them at the other word.</summary>
    [Check]
    public void ALayerIsSwitchedAsTheUpdateEndsWithItsThingsAndItsPatches()
    {
        using StandInWorld world = Nighted().Setup();
        var asked = new Condition { Kind = ConditionKind.LayerOn, About = "night" };
        Expect.Equal(0, world.Room.Enemies.Count);
        Expect.True(CornerIsSolid(world));
        Expect.False(asked.IsTrue(world.Room));

        world.Room.Triggered("dusk");
        Expect.False(world.Room.LayerIsOn("night"));
        Expect.Equal(0, world.Room.Enemies.Count);
        world.Step(1);
        Expect.True(world.Room.LayerIsOn("night"));
        Expect.True(asked.IsTrue(world.Room));
        Expect.Equal("Owl", string.Join(" ", world.Room.Enemies.Select(enemy => enemy.Name.ToString())));
        Expect.False(CornerIsSolid(world));
        var owl = (StandInEnemy)world.Room.Enemies[0];
        world.Step(3);
        Expect.True(owl.UpdatesBehaved > 0, "the layer's enemy takes its turns");

        world.Room.Triggered("dawn");
        world.Step(1);
        Expect.False(world.Room.LayerIsOn("night"));
        Expect.Equal(0, world.Room.Enemies.Count);
        Expect.True(CornerIsSolid(world));

        world.Room.TurnLayer("night", on: true);
        world.Step(1);
        Expect.Equal(1, world.Room.Enemies.Count);
        Expect.False(ReferenceEquals(owl, world.Room.Enemies[0]), "the layer's things are made anew each time it is switched on");
    }

    /// <summary>A layer whose condition holds as the room is set up is on from the first; one with none begins off.</summary>
    [Check]
    public void ALayerWhoseConditionHoldsIsOnAsTheRoomIsSetUp()
    {
        using StandInWorld world = Nighted(new Condition { Kind = ConditionKind.FactRecorded, About = "night_fell" });
        world.Session.Progress.Record("night_fell");
        world.Setup();

        Expect.True(world.Room.LayerIsOn("night"));
        Expect.Equal(1, world.Room.Enemies.Count);
        Expect.False(CornerIsSolid(world));
    }

    /// <summary>A word that switches no layer of the room, and a layer the room has none of, are errors.</summary>
    [Check]
    public void AWordOrALayerTheRoomHasNoneOfIsAnError()
    {
        using StandInWorld world = Nighted().Setup();
        Expect.Throws<InvalidOperationException>(() => world.Room.Triggered("noon"));
        Expect.Throws<InvalidOperationException>(() => world.Room.TurnLayer("day", on: true));
        Expect.Throws<InvalidOperationException>(() => world.Room.LayerIsOn("day"));
    }

    /// <summary>A room built of its file has its layers, and is given each thing that names one in place of the thing.</summary>
    [Check]
    public void ARoomBuiltOfItsFileIsGivenTheThingsOfItsLayersAndNotTheThings()
    {
        using var assets = new TempAssets();
        assets.With("rooms/wood.room", """
            { "layers": { "night": { "when": { "fact_recorded": "night_fell" }, "patches": ["gate shut"], "on_at": "dusk", "off_at": "dawn" } },
              "things": { "Owl": { "kind": "stand_in_enemy", "at": [120, 64], "layer": "night" },
                          "Lark": { "kind": "stand_in_enemy", "at": [40, 64] } } }
            """);
        Room room = new RoomBuilder(assets.Library, [PlacedKind.Of<StandInEnemy>()]).Build("rooms/wood.room");
        try
        {
            Expect.True(room.GetNodeOrNull("Owl") is null, "a thing of a layer is not made as the room is built");
            Expect.True(room.GetNodeOrNull("Lark") is StandInEnemy, "a thing of no layer is made");
            Expect.Equal(1, room.Layers.Count);
            RoomLayer night = room.Layers[0];
            Expect.Equal("night dusk dawn gate shut", $"{night.ResourceName} {night.OnAt} {night.OffAt} {string.Join(",", night.Patches)}");
            Expect.Equal(ConditionKind.FactRecorded, night.When!.Kind);
        }
        finally
        {
            room.Free();
        }
    }
}
