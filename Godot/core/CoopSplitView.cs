using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Engine.Core;

/// <summary>How co-operative play handles players who leave the main camera's view.</summary>
public enum CoopCameraMode
{
    /// <summary>Teleport off-screen joined players to Player 1 (or a visible ally) after a short grace period.</summary>
    Teleport,

    /// <summary>Dynamically zoom out to fit all living players on screen, teleporting only if past max zoom-out.</summary>
    FitAll,

    /// <summary>Dynamically split the screen into per-player panes within the same room when players separate.</summary>
    SplitScreen,
}

/// <summary>
/// Same-room dynamic split-screen overlay for co-operative play: shares the main <see cref="World2D"/> across
/// dedicated <see cref="SubViewport"/> panes when living players separate beyond one screen, and hides itself
/// automatically when they come back together, keeping the shared HUD on top.
/// <list type="bullet">
/// <item>2 living players: left / right halves.</item>
/// <item>3 living players: 2 on top (left / right), 1 full-width on bottom.</item>
/// <item>4 living players: 2x2 quadrants.</item>
/// </list>
/// </summary>
internal sealed partial class CoopSplitView : CanvasLayer
{
    /// <summary>Player badge colours matching the HUD (P1 amber, P2 blue, P3 green, P4 pink).</summary>
    private static readonly Color[] SlotColours =
    [
        new Color(1f, 0.72f, 0.2f),
        new Color(0.25f, 0.65f, 1f),
        new Color(0.35f, 0.9f, 0.4f),
        new Color(1f, 0.35f, 0.65f),
    ];

    /// <summary>Extra pixels outside/inside the view for split hysteresis so the view does not flicker at the edge.</summary>
    private const int SplitOutMargin = 12, MergeInMargin = 20;

    /// <summary>Width of the divider line between panes, in game pixels.</summary>
    private const int DividerSize = 2;

    /// <summary>The panes created for split-screen (up to 4).</summary>
    private readonly List<Pane> _panes = [];

    /// <summary>Opaque dark backdrop covering the entire play area behind the panes so the un-split room never bleeds through.</summary>
    private readonly ColorRect _backdrop = new()
    {
        Name = "SplitBackdrop",
        Color = new Color(0.03f, 0.03f, 0.05f),
        MouseFilter = Control.MouseFilterEnum.Ignore,
    };

    /// <summary>Whether split-screen is currently active.</summary>
    public bool IsSplit { get; private set; }

    /// <summary>One player's viewport pane in split-screen.</summary>
    private sealed class Pane
    {
        public required SubViewportContainer Container { get; init; }
        public required SubViewport Viewport { get; init; }
        public required ColorRect Badge { get; init; }
    }

    public CoopSplitView()
    {
        Name = "CoopSplitView";
        Visible = false;
        Offset = Vector2.Zero;
        AddChild(_backdrop);
    }

    /// <summary>Computes the pane rectangles (in game pixels) for <paramref name="count"/> living players
    /// inside an available area starting at (0, <paramref name="topY"/>) of size <paramref name="availW"/> x <paramref name="availH"/>.</summary>
    public static Rect2I[] ComputeLayout(int count, int topY, int availW, int availH)
    {
        int clamped = Math.Clamp(count, 2, 4);
        int halfW = Math.Max(32, (availW - DividerSize) / 2);
        int rightX = halfW + DividerSize;
        int rightW = Math.Max(32, availW - rightX);

        if (clamped == 2)
        {
            // 2 players: left / right halves.
            return
            [
                new Rect2I(0, topY, halfW, availH),
                new Rect2I(rightX, topY, rightW, availH),
            ];
        }

        int halfH = Math.Max(32, (availH - DividerSize) / 2);
        int botY = topY + halfH + DividerSize;
        int botH = Math.Max(32, topY + availH - botY);

        if (clamped == 3)
        {
            // 3 players: 2 on top (left / right), 1 full-width on bottom.
            return
            [
                new Rect2I(0, topY, halfW, halfH),
                new Rect2I(rightX, topY, rightW, halfH),
                new Rect2I(0, botY, availW, botH),
            ];
        }

        // 4 players: 2x2 quadrants.
        return
        [
            new Rect2I(0, topY, halfW, halfH),
            new Rect2I(rightX, topY, rightW, halfH),
            new Rect2I(0, botY, halfW, botH),
            new Rect2I(rightX, botY, rightW, botH),
        ];
    }

    /// <summary>Updates split-screen state, layout, and per-pane camera transforms for the current frame.</summary>
    /// <param name="session">The active session.</param>
    /// <param name="room">The active room.</param>
    /// <param name="stripHeight">HUD strip height at the top of the screen, in game pixels.</param>
    public void Refresh(GameSession session, Room room, int stripHeight)
    {
        if (session.Mode is not PlayingMode || !session.Coop
            || session.Definition.CoopCameraModeOf(session) != CoopCameraMode.SplitScreen
            || session.Shown.IsHeld || room.ViewHeld)
        {
            SetActive(false);
            return;
        }

        List<Player> living = [.. room.PlayersInRoom.Where(player => !player.IsDeadWaiting && !player.IsDying)];
        if (living.Count < 2)
        {
            SetActive(false);
            return;
        }

        PixelRect playView = session.PlayView;
        bool shouldSplit = IsSplit
            ? living.Any(player => !Inside(playView, player.Position, -MergeInMargin))
            : living.Any(player => !Inside(playView, player.Position, SplitOutMargin));

        if (!shouldSplit)
        {
            SetActive(false);
            return;
        }

        Viewport? mainViewport = GetViewport();
        if (mainViewport is null)
        {
            SetActive(false);
            return;
        }

        // CanvasLayer coordinates map directly to GamePicture's Size2DOverride (0..displaySize.X, 0..displaySize.Y).
        Vector2I displaySize = session.Shown.Size;
        int topY = Math.Max(0, stripHeight);
        int availW = Math.Max(64, displaySize.X);
        int availH = Math.Max(64, displaySize.Y - topY);

        Offset = Vector2.Zero;
        _backdrop.Position = new Vector2(0, topY);
        _backdrop.Size = new Vector2(availW, availH);

        int count = Math.Min(living.Count, 4);
        EnsurePanes(count, mainViewport.World2D);
        Rect2I[] rects = ComputeLayout(count, topY, availW, availH);

        Rect2 area = room.DrawnArea;
        Vector2 roomPos = room.Position;
        Vector2 roomScale = room.Scale;

        for (int i = 0; i < _panes.Count; i++)
        {
            Pane pane = _panes[i];
            bool used = i < count;
            pane.Container.Visible = used;
            pane.Badge.Visible = used;
            if (!used)
            {
                pane.Viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
                continue;
            }

            Rect2I rect = rects[i];
            pane.Container.Position = new Vector2(rect.Position.X, rect.Position.Y);
            pane.Container.Size = new Vector2(rect.Size.X, rect.Size.Y);
            pane.Viewport.Size2DOverride = rect.Size;
            pane.Viewport.Size2DOverrideStretch = true;
            pane.Viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Always;
            if (pane.Viewport.World2D != mainViewport.World2D)
                pane.Viewport.World2D = mainViewport.World2D;

            Player target = living[i];
            int slot = Math.Clamp(session.PlayerSlot(target), 0, SlotColours.Length - 1);
            pane.Badge.Color = SlotColours[slot];
            pane.Badge.Position = new Vector2(rect.Position.X + 3, rect.Position.Y + 3);
            pane.Badge.Size = new Vector2(6, 4);

            // Centre this pane on target's room position, clamped to the room's drawn area.
            float cx = target.Position.X.Whole;
            float cy = target.Position.Y.Whole;
            if (area.Size.X > rect.Size.X)
                cx = Math.Clamp(cx, area.Position.X + rect.Size.X * 0.5f, area.End.X - rect.Size.X * 0.5f);
            else if (area.Size.X > 0)
                cx = area.Position.X + area.Size.X * 0.5f;
            if (area.Size.Y > rect.Size.Y)
                cy = Math.Clamp(cy, area.Position.Y + rect.Size.Y * 0.5f, area.End.Y - rect.Size.Y * 0.5f);
            else if (area.Size.Y > 0)
                cy = area.Position.Y + area.Size.Y * 0.5f;

            // Room is at roomPos in World2D; translate so target sits at the exact centre of this pane.
            Vector2 worldOfTarget = roomPos + new Vector2(cx * roomScale.X, cy * roomScale.Y);
            Vector2 paneCentre = new(rect.Size.X * 0.5f, rect.Size.Y * 0.5f);
            pane.Viewport.CanvasTransform = new Transform2D(0, paneCentre - worldOfTarget);
        }

        SetActive(true);
    }

    /// <summary>Hides split-screen and disables its SubViewports so zero GPU work is spent when inactive.</summary>
    public void SetActive(bool active)
    {
        IsSplit = active;
        Visible = active;
        if (!active)
        {
            foreach (Pane pane in _panes)
            {
                pane.Container.Visible = false;
                pane.Badge.Visible = false;
                pane.Viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
            }
        }
    }

    private void EnsurePanes(int count, World2D world)
    {
        while (_panes.Count < count)
        {
            int index = _panes.Count;
            var viewport = new SubViewport
            {
                Name = $"SplitViewport{index}",
                World2D = world,
                HandleInputLocally = false,
                Size2DOverrideStretch = true,
                CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Nearest,
                RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled,
            };
            var container = new SubViewportContainer
            {
                Name = $"SplitPane{index}",
                Stretch = true,
                MouseFilter = Control.MouseFilterEnum.Ignore,
                Visible = false,
            };
            container.AddChild(viewport);
            AddChild(container);

            var badge = new ColorRect
            {
                Name = $"SplitBadge{index}",
                MouseFilter = Control.MouseFilterEnum.Ignore,
                Visible = false,
            };
            AddChild(badge);
            _panes.Add(new Pane { Container = container, Viewport = viewport, Badge = badge });
        }
    }

    private static bool Inside(PixelRect rect, PixelPosition place, int margin) =>
        place.X.Whole >= rect.Left - margin && place.X.Whole <= rect.Right + margin
        && place.Y.Whole >= rect.Top - margin && place.Y.Whole <= rect.Bottom + margin;
}
