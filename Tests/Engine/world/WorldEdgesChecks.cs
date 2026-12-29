using Engine.Input;
using Engine.Shared;
using Engine.Tests.Content;
using Engine.Tests.Core;
using Engine.World;
using Godot;

namespace Engine.Tests.World;

/// <summary>Checks of a world joined by where its rooms lie (<see cref="WorldEdges"/>): the exits made along the rooms' edges, and the arrival through one.</summary>
public sealed class WorldEdgesChecks
{
    /// <summary>A room of the area "land" with no exits of its own, its cells 256 pixels across and 96 down.</summary>
    private static RoomOutline Outlined(string scene, Vector2I cell, params Vector2I[] cells) =>
        new(scene, new RoomPlace(scene == "far" ? "elsewhere" : "land", cell), cells, new Vector2I(256, 96), [], [], []);

    /// <summary>A tall room with two rooms against its right side, one above the other, and a room of another area where a fourth would lie.</summary>
    private static IReadOnlyList<RoomOutline> Joined() => WorldEdges.Join(
    [
        Outlined("tall", new Vector2I(0, 0), new Vector2I(0, 0), new Vector2I(0, 1)),
        Outlined("upper", new Vector2I(1, 0), new Vector2I(0, 0)),
        Outlined("lower", new Vector2I(1, 1), new Vector2I(0, 0)),
        Outlined("far", new Vector2I(2, 0), new Vector2I(0, 0)),
    ]);

    /// <summary>The exits of <paramref name="room"/>, each as its name, where it leads and the region it covers.</summary>
    private static string ExitsOf(IReadOnlyList<RoomOutline> rooms, string room) => string.Join("; ", rooms.Single(each => each.Scene == room).Exits
        .Cast<JoinedEdge>().Select(edge => $"{edge.Ref.Exit} > {edge.LeadsTo!.Value.Room}.{edge.LeadsTo!.Value.Exit} [{edge.Area.Left},{edge.Area.Top} {edge.Area.Width}x{edge.Area.Height}]"));

    /// <summary>One side of a room that lies against two rooms has an exit for each stretch, each leading to the exit that leads back; rooms of another area are not joined.</summary>
    [Check]
    public void EachStretchOfAnEdgeSharedWithARoomIsAnExitThatLeadsToItsFellow()
    {
        IReadOnlyList<RoomOutline> rooms = Joined();
        Expect.Equal("EdgeRight0_0 > upper.EdgeLeft0_0 [255,0 1x96]; EdgeRight0_1 > lower.EdgeLeft0_0 [255,96 1x96]", ExitsOf(rooms, "tall"));
        Expect.Equal("EdgeLeft0_0 > tall.EdgeRight0_0 [0,0 1x96]; EdgeBottom0_0 > lower.EdgeTop0_0 [0,95 256x1]", ExitsOf(rooms, "upper"));
        Expect.Equal("EdgeLeft0_0 > tall.EdgeRight0_1 [0,0 1x96]; EdgeTop0_0 > upper.EdgeBottom0_0 [0,0 256x1]", ExitsOf(rooms, "lower"));
        Expect.Equal("", ExitsOf(rooms, "far"));

        // The index takes them as it takes the exits rooms' files place, and the layout says where each leads.
        using var assets = new TempAssets();
        WorldIndex index = WorldIndex.Of(rooms, assets.Library);
        Expect.Equal(new ExitRef("lower", "EdgeLeft0_0"), index.Authored.LeadsTo(new ExitRef("tall", "EdgeRight0_1")));
        Expect.Equal(2, index.EdgesOf("tall").Count);
    }

    /// <summary>A run of cells against one room is one exit along them all.</summary>
    [Check]
    public void ARunOfCellsAgainstOneRoomIsOneExit()
    {
        IReadOnlyList<RoomOutline> rooms = WorldEdges.Join(
        [
            Outlined("wide", new Vector2I(0, 0), new Vector2I(0, 0), new Vector2I(1, 0), new Vector2I(2, 0)),
            Outlined("under", new Vector2I(1, 1), new Vector2I(0, 0), new Vector2I(1, 0)),
        ]);
        Expect.Equal("EdgeBottom1_0 > under.EdgeTop0_0 [256,95 512x1]", ExitsOf(rooms, "wide"));
        Expect.Equal("EdgeTop0_0 > wide.EdgeBottom1_0 [0,0 512x1]", ExitsOf(rooms, "under"));
    }

    /// <summary>Two rooms that hold one cell of an area cannot be joined by where they lie.</summary>
    [Check]
    public void TwoRoomsThatHoldOneCellAreRefused() =>
        Expect.Throws<InvalidOperationException>(() => WorldEdges.Join([Outlined("one", Vector2I.Zero, Vector2I.Zero), Outlined("other", Vector2I.Zero, Vector2I.Zero)]));

    /// <summary>Whoever passes through an edge arrives at the same place of the world, their body just inside the edge arrived at.</summary>
    [Check]
    public void AnArrivalThroughAnEdgeIsAtTheSamePlaceAlongIt()
    {
        IReadOnlyList<RoomOutline> rooms = Joined();
        JoinedEdge left = rooms[0].Exits.Cast<JoinedEdge>().Single(edge => edge.Ref.Exit == "EdgeRight0_1");
        JoinedEdge reached = rooms[2].Exits.Cast<JoinedEdge>().Single(edge => edge.Ref.Exit == "EdgeLeft0_0");

        // In the tall room at (251, 150), a body 8 wide and 20 tall about their feet: in the lower room, 96 pixels lower in the world, that is 54 down.
        PixelPosition at = PixelPosition.FromWhole(251, 150);
        Expect.Equal(PixelPosition.FromWhole(4, 54), reached.ArrivalFrom(left, at, new PixelRect(247, 130, 8, 20)));
        // And back: their body's right edge on the tall room's right edge.
        Expect.Equal(PixelPosition.FromWhole(252, 150), left.ArrivalFrom(reached, PixelPosition.FromWhole(4, 54), new PixelRect(0, 34, 8, 20)));
    }

    /// <summary>In a game whose rooms are joined by where they lie, walking out of a room's side comes into the room lying there, at the same height, with no exit placed.</summary>
    [Check]
    public void WalkingOutOfARoomsSideComesIntoTheRoomLyingThere()
    {
        using var game = new StandInGame();
        game.Definition.JoinsRoomsByPlace = true;
        game.Step(2);
        Expect.Equal("a", game.Session.RoomInPlay!.Scene);
        Expect.True(game.Session.RoomInPlay.GetNodeOrNull("EdgeRight0_0") is RoomExit, "the room is given the exit along its right edge");

        game.StepUntil(() => game.Session.RoomInPlay!.Scene == "b", GameAction.Right);
        Engine.Actors.Player player = game.Session.Player;
        Expect.Equal(0, player.BodyRect.Left);
        Expect.Equal(60, player.Position.Y.Whole);

        // They go on into the room, and back out of its left side into the first.
        game.Step(20, GameAction.Right);
        Expect.Equal("b", game.Session.RoomInPlay!.Scene);
        game.StepUntil(() => game.Session.RoomInPlay!.Scene == "a", GameAction.Left);
        Expect.Equal(256, game.Session.Player.BodyRect.Right);
    }
}
