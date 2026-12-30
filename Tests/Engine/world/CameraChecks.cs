using Engine.Shared;
using Engine.Tests.Content;
using Engine.World;

namespace Engine.Tests.World;

/// <summary>
/// Checks of what a game says of the camera: the size of a room's screens, how far in from the view's corner the
/// screen that decides its way is taken, and what a view counted back to before the room's start does.
/// </summary>
public sealed class CameraChecks
{
    private static readonly ViewTracking Tracking = new(128, Rising: false, 112, 112);

    [Check]
    public void TheViewIsKeptInARoomOfTheGamesOwnScreens()
    {
        using var assets = new TempAssets();
        var cells = new RoomScrollCells();
        cells.Load(2, 2, [ScreenScroll.Open, ScreenScroll.Open, ScreenScroll.Open, ScreenScroll.Open], "", assets.Library);
        var camera = new Camera(100, 80) { ClosedScreenDrift = 2, Screen = 128 };
        camera.EnterRoom(cells, 2, 2);

        camera.Place(1000, 1000);

        Expect.Equal(48, camera.LowerRest);
        Expect.Equal(128, camera.Left);
        Expect.Equal(128 + 48, camera.Top);
        Expect.Equal(-1, camera.ScreenOf(-1));
        Expect.Equal(1, camera.ScreenOf(128));
    }

    /// <summary>
    /// A room given with its own size keeps a view of any size inside that rectangle, though the room is no whole
    /// number of screens; and in a room smaller than the view, the view stands at the room's start.
    /// </summary>
    [Check]
    public void TheViewIsKeptInsideARoomsOwnRectangleWhereTheRoomGivesItsSize()
    {
        using var assets = new TempAssets();
        var cells = new RoomScrollCells();
        cells.Load(2, 2, [ScreenScroll.Open, ScreenScroll.Open, ScreenScroll.Open, ScreenScroll.Open], "", assets.Library);
        var camera = new Camera(320, 180) { Screen = 256, ClosedScreenDrift = 2 };
        camera.EnterRoom(cells, 2, 2, ownSize: (400, 300));

        camera.Place(1000, 1000);
        Expect.Equal(80, camera.Left);
        Expect.Equal(120, camera.Top);

        // Following a player who runs to the room's far corner, it stops at the same edges.
        camera.Place(0, 0);
        PixelPosition before = PixelPosition.FromWhole(160, 90);
        for (int update = 0; update < 200; update++)
        {
            PixelPosition now = PixelPosition.FromWhole(Math.Min(396, before.X.Whole + 4), Math.Min(296, before.Y.Whole + 4));
            camera.Track(before, now, Tracking, frozen: false);
            before = now;
            Expect.True(camera.Left <= 80 && camera.Top <= 120, $"the view went to ({camera.Left}, {camera.Top})");
        }

        Expect.Equal(80, camera.Left);
        Expect.Equal(120, camera.Top);

        camera.EnterRoom(cells, 1, 1, ownSize: (200, 100));
        camera.Place(50, 50);
        Expect.Equal(0, camera.Left);
        Expect.Equal(0, camera.Top);
    }

    /// <summary>
    /// A view less than a screen tall, low in an open screen above a closed one: its middle is in the open screen, and
    /// half a screen down from its top is in the closed one, which a view that asks there drifts across out of.
    /// </summary>
    [Check]
    public void TheScreenThatDecidesTheWayIsUnderTheViewsMiddleUnlessTheGameSaysHowFarIn()
    {
        using var assets = new TempAssets();
        int LeftAfterAnUpdate(Camera camera)
        {
            var cells = new RoomScrollCells();
            cells.Load(2, 2, [ScreenScroll.Open, ScreenScroll.Open, ScreenScroll.Closed, ScreenScroll.Open], "", assets.Library);
            camera.EnterRoom(cells, 2, 2);
            camera.Place(0, 0);
            camera.MoveTo(0, 136);
            PixelPosition player = PixelPosition.FromWhole(128, 200);
            camera.Track(player, player, Tracking, frozen: false);
            return camera.Left;
        }

        Expect.Equal(0, LeftAfterAnUpdate(new Camera(256, 224) { ClosedScreenDrift = 2 }));
        Expect.Equal(3, LeftAfterAnUpdate(new Camera(256, 224) { ClosedScreenDrift = 2, CheckedAcrossIn = 128, CheckedDownIn = 128 }));
    }

    /// <summary>
    /// A view left of the room, in a closed screen: counted from the room's start it stays in the room, and for a game
    /// whose view cannot be below nothing it goes to the screen's far boundary.
    /// </summary>
    [Check]
    public void AViewCountedBackToBeforeTheRoomIsCountedFromItsStartUnlessTheGameSaysOtherwise()
    {
        using var assets = new TempAssets();
        int LeftAfterAnUpdate(Camera camera)
        {
            var cells = new RoomScrollCells();
            cells.Load(2, 1, [ScreenScroll.Closed, ScreenScroll.Open], "", assets.Library);
            camera.EnterRoom(cells, 2, 1);
            camera.Place(0, 0);
            camera.MoveTo(-10, 0);
            PixelPosition player = PixelPosition.FromWhole(128, 100);
            camera.Track(player, player, Tracking, frozen: false);
            return camera.Left;
        }

        Expect.Equal(0, LeftAfterAnUpdate(new Camera(256, 224) { ClosedScreenDrift = 2 }));
        Expect.Equal(256, LeftAfterAnUpdate(new Camera(256, 224) { ClosedScreenDrift = 2, BelowNothingIsPastEveryBoundary = true }));
    }
}
