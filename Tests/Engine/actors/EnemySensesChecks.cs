using Engine.Actors;
using Engine.Shared;
using Engine.Tests.World;

namespace Engine.Tests.Actors;

/// <summary>Checks of what an enemy can ask about the player.</summary>
public sealed class EnemySensesChecks
{
    private static readonly string[] OpenRoom = ["................", "................", "................", "................", "................", "################"];

    private static readonly string[] WalledRoom = ["................", "................", ".......#........", ".......#........", ".......#........", "################"];

    [Check]
    public void TheReachIsNotWithinItselfAndABoxNeedsBothWays()
    {
        // The player stands with its place at (40, 64): 80 across from the enemy and 8 above it.
        using var world = WorldWith(OpenRoom, 40, out SensingEnemy enemy, 120, 72);
        int across = Math.Abs(world.Player.Position.X.Whole - 120), down = Math.Abs(world.Player.Position.Y.Whole - 72);

        Expect.True(enemy.WithinAcross(across + 1));
        Expect.False(enemy.WithinAcross(across));
        Expect.True(enemy.WithinDown(down + 1));
        Expect.False(enemy.WithinDown(down));
        Expect.True(enemy.Within(across + 1, down + 1));
        Expect.False(enemy.Within(across + 1, down));
        Expect.False(enemy.Within(across, down + 1));
    }

    [Check]
    public void ThePlayerIsAheadOnTheSideTheEnemyFaces()
    {
        using var world = WorldWith(OpenRoom, 40, out SensingEnemy enemy, 120, 72);
        enemy.Facing = Facing.Left;
        Expect.True(enemy.Ahead);
        Expect.True(enemy.AheadWithin(200));
        Expect.False(enemy.AheadWithin(16));
        enemy.Facing = Facing.Right;
        Expect.False(enemy.Ahead);
        Expect.False(enemy.AheadWithin(200));
    }

    [Check]
    public void ThePlayerFacesTheEnemyWhenLookingItsWay()
    {
        using var world = WorldWith(OpenRoom, 40, out SensingEnemy enemy, 120, 72);
        world.Player.Facing = Facing.Right;
        Expect.True(enemy.Faced);
        world.Player.Facing = Facing.Left;
        Expect.False(enemy.Faced);
    }

    [Check]
    public void AWallBetweenThemBreaksTheLineAndOpenAirDoesNot()
    {
        using var open = WorldWith(OpenRoom, 40, out SensingEnemy seen, 200, 64);
        Expect.True(seen.HasLine);

        using var walled = WorldWith(WalledRoom, 40, out SensingEnemy hidden, 200, 64);
        Expect.False(hidden.HasLine);

        // Over the wall's top the line is clear.
        Expect.True(walled.Room.HasClearLine(PixelPosition.FromWhole(40, 16), PixelPosition.FromWhole(200, 16)));
    }

    /// <summary>In a room that is not dark an enemy sees a player within its reach and in a clear line; in a dark one, only one a light reaches, unless it sees in the dark.</summary>
    [Check]
    public void InADarkRoomAnEnemySeesOnlyAPlayerALightReaches()
    {
        using var world = new StandInWorld(OpenRoom).StartAt(40, 80);
        Engine.Values.PlayerValues values = Core.StandInPlayer.StandardValues();
        values.Light = new Engine.Values.LightData { Across = 24, Down = 24, Needs = "lantern" };
        world.Assets.With(Core.StandInPlayer.ValuesFile, values.Serialize());
        world.Assets.With("owl.json", """{ "health": 10, "contact_damage": 0, "sees_in_dark": true }""");
        world.Room.Versions.Add(new Engine.World.RoomVersion { ResourceName = "night", Dark = true });
        SensingEnemy enemy = world.Place(new SensingEnemy { Name = "Enemy" }, 200, 64);
        SensingEnemy owl = world.Place(new SensingEnemy { Name = "Owl", DataFile = "owl.json" }, 200, 64);
        world.Setup();
        PixelPosition player = world.Player.Position;

        Expect.True(world.Room.IsDark);
        Expect.False(world.Room.IsLit(player));
        Expect.True(enemy.HasLine, "the line is clear");
        Expect.False(enemy.Sees(400, 400), "no light reaches the player");
        Expect.True(owl.Sees(400, 400), "one that sees in the dark sees them");

        // The player's own light, once they have what it needs, reaches less than 24 pixels about them.
        world.Player.Inventory.Collect("lantern");
        Expect.True(world.Room.IsLit(player));
        Expect.True(world.Room.IsLit(PixelPosition.FromWhole(player.X.Whole + 23, player.Y.Whole - 23)));
        Expect.False(world.Room.IsLit(PixelPosition.FromWhole(player.X.Whole + 24, player.Y.Whole)));
        Expect.True(enemy.Sees(400, 400));
        Expect.False(enemy.Sees(100, 400), "the player is beyond its reach");
    }

    /// <summary>A shot that carries a light lights where it lies, and no longer once it is gone.</summary>
    [Check]
    public void AShotThatCarriesALightLightsWhereItLies()
    {
        using var world = new StandInWorld(OpenRoom).StartAt(40, 80);
        world.Room.Versions.Add(new Engine.World.RoomVersion { ResourceName = "night", Dark = true });
        SensingEnemy enemy = world.Place(new SensingEnemy { Name = "Enemy" }, 200, 64);
        world.Setup();
        Expect.False(enemy.Sees(400, 400));

        PixelPosition player = world.Player.Position;
        var flare = Projectiles.Of(
            new Hit(0, HitSide.Player, new HitKind("flare")), PixelPosition.FromWhole(player.X.Whole + 8, player.Y.Whole - 4), PixelVelocity.Zero,
            new ProjectileSettings { Light = new Engine.Values.LightData { Across = 32, Down = 32 }, LastsUpdates = 5 }, world.Player);
        world.Room.Spawn(flare);
        Expect.True(world.Room.IsLit(player));
        Expect.True(enemy.Sees(400, 400));

        world.Step(10);
        Expect.Equal(0, world.Room.Projectiles.Count);
        Expect.False(world.Room.IsLit(player));
        Expect.False(enemy.Sees(400, 400));
    }

    /// <summary>What is drawn of a dark room covers all of it on the display but what its lights reach, and nothing of a room that is not dark.</summary>
    [Check]
    public void TheDarkIsDrawnOverAllOfADarkRoomButWhatItsLightsReach()
    {
        var shown = new PixelRect(0, 0, 100, 60);
        Expect.Equal(1, Engine.World.DarkCover.Unlit(shown, []).Count);
        var unlit = Engine.World.DarkCover.Unlit(shown, [new PixelRect(40, 20, 20, 20), new PixelRect(90, 50, 40, 40)]);
        Expect.Equal(
            "0,0 100x20; 0,20 40x20; 60,20 40x20; 0,40 100x10; 0,50 90x10",
            string.Join("; ", unlit.Select(rect => $"{rect.Left},{rect.Top} {rect.Width}x{rect.Height}")));

        using var world = new StandInWorld(OpenRoom).StartAt(40, 80);
        Engine.Values.PlayerValues values = Core.StandInPlayer.StandardValues();
        values.Light = new Engine.Values.LightData { Across = 24, Down = 24 };
        world.Assets.With(Core.StandInPlayer.ValuesFile, values.Serialize());
        world.Room.Layers.Add(new Engine.World.RoomLayer { ResourceName = "night", Darkens = true });
        world.Setup();
        world.Step(1);
        Expect.Equal(0, world.Room.Dark!.Covered.Count);

        world.Room.TurnLayer("night", on: true);
        world.Step(1);
        PixelPosition player = world.Player.Position;
        IReadOnlyList<PixelRect> covered = world.Room.Dark.Covered;
        Expect.True(covered.Count > 0);
        Expect.False(covered.Any(rect => rect.Contains(player.X.Whole, player.Y.Whole)), "where the player's light reaches is not covered");
        Expect.False(covered.Any(rect => rect.Contains(player.X.Whole + 23, player.Y.Whole - 23)));
        Expect.True(covered.Any(rect => rect.Contains(player.X.Whole + 24, player.Y.Whole)), "just beyond its reach is");
    }

    /// <summary>A layer of the room that darkens it makes it dark while it is on.</summary>
    [Check]
    public void ALayerThatDarkensTheRoomMakesItDarkWhileItIsOn()
    {
        using var world = new StandInWorld(OpenRoom).StartAt(40, 80);
        world.Room.Layers.Add(new Engine.World.RoomLayer { ResourceName = "night", Darkens = true });
        world.Setup();
        Expect.False(world.Room.IsDark);
        Expect.True(world.Room.IsLit(world.Player.Position));

        world.Room.TurnLayer("night", on: true);
        world.Step(1);
        Expect.True(world.Room.IsDark);
        Expect.False(world.Room.IsLit(world.Player.Position));
    }

    private static StandInWorld WorldWith(string[] rows, int playerX, out SensingEnemy enemy, int x, int y)
    {
        var world = new StandInWorld(rows).StartAt(playerX, 80);
        enemy = world.Place(new SensingEnemy { Name = "Enemy" }, x, y);
        world.Setup();
        return world;
    }
}

/// <summary>A stand-in enemy that lets a check ask what every enemy can ask about the player.</summary>
public partial class SensingEnemy : StandInEnemy
{
    public bool WithinAcross(int reach) => PlayerWithinAcross(reach);

    public bool WithinDown(int reach) => PlayerWithinDown(reach);

    public bool Within(int across, int down) => PlayerWithin(across, down);

    public bool Ahead => PlayerIsAhead;

    public bool AheadWithin(int reach) => PlayerAheadWithin(reach);

    public bool Faced => PlayerFacesIt;

    public bool HasLine => HasClearLineToPlayer();

    public bool Sees(int across, int down) => SeesPlayer(across, down);
}
