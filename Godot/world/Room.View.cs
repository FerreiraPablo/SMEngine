using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Engine.World;

public partial class Room
{
    /// <summary>
    /// Where in the view the player is kept: how many pixels from its left edge while they face right, and while they
    /// face left; the middle of the standard screen unless the room says. The room's own until something says otherwise for a while (<see cref="KeepPlayerInViewAt"/>).
    /// </summary>
    [Export]
    public Vector2I PlayerInView { get; set; } = new(Core.GameSession.StandardScreen.X / 2, Core.GameSession.StandardScreen.X / 2);

    /// <summary>How many pixels above the player the view's top makes for while they move up; half the standard screen unless the room says.</summary>
    [Export]
    public int ViewAboveWhileRising { get; set; } = Core.GameSession.StandardScreen.Y / 2;

    /// <summary>How many pixels above the player the view's top makes for while they move any other way; half the standard screen unless the room says.</summary>
    [Export]
    public int ViewAboveOtherwise { get; set; } = Core.GameSession.StandardScreen.Y / 2;

    /// <summary>Whether the view stays where the room holds it and does not follow the player.</summary>
    [Export]
    public bool ViewHeld { get; set; }

    /// <summary>Where the view's top-left corner stands in a room that holds it.</summary>
    [Export]
    public Vector2I ViewHeldAt { get; set; }

    /// <summary>Keeps the player elsewhere in the view until the room is next set up or this is called again: what a boss that fills the view asks for.</summary>
    /// <param name="facingRight">How many pixels from the view's left edge they are kept while they face right.</param>
    /// <param name="facingLeft">How many pixels from the view's left edge they are kept while they face left.</param>
    public void KeepPlayerInViewAt(int facingRight, int facingLeft) => _playerInView = new Vector2I(facingRight, facingLeft);

    /// <summary>Moves the view to follow the player, as far as the room's screens let it, and brings it down to any floor that holds it.</summary>
    /// <param name="frozen">Whether the room's surroundings are held still on this update, which the camera is told as it tracks.</param>
    private void Follow(bool frozen)
    {
        if (ViewHeld)
        {
            Session.Camera.MoveTo(ViewHeldAt.X, ViewHeldAt.Y);
            return;
        }

        if (Player.State is DyingState)
            return;
        if (Player.ViewFollowsSlowly is { } slowly)
        {
            Session.Camera.TrackSlowly(Player.Position, slowly.Step, slowly.Middle, frozen);
        }
        else
        {
            // The view leads a player on the way up, which a rise gravity has slowed to rest or past it still is
            // until their state turns it into a fall: by their own word for it, not by the sign of their speed.
            var tracking = new ViewTracking(
                Player.ViewFacing == Facing.Right ? _playerInView.X : _playerInView.Y,
                Player.IsRising, ViewAboveWhileRising, ViewAboveOtherwise);
            Session.Camera.Track(_playerAtUpdateStart, Player.Position, tracking, frozen);
        }

        foreach (ViewFloor floor in _viewFloors)
        {
            if (floor.IsHolding)
                Session.Camera.KeepAtOrBelow(floor.LowestTop);
        }
    }

    /// <summary>
    /// The area the room is drawn over, in its own pixels: its terrain, and whatever its turning floors cover as they
    /// are now turned, where a floor reaches past the terrain (a tilting shaft's is a plane far wider than its
    /// terrain). What lies behind the room and what is laid over it are drawn only within it; its liquid is drawn
    /// across all the display shows (<see cref="LiquidArea"/>). It is asked each frame, and makes nothing.
    /// </summary>
    public Rect2 DrawnArea
    {
        get
        {
            // A floor cut at the room adds nothing to it.
            var area = new Rect2(0, 0, Terrain.WidthInPixels, Terrain.HeightInPixels);
            foreach (Backdrop backdrop in _backdrops)
            {
                if (backdrop is TurningFloor { Visible: true, CutAtRoom: false, Covers: { } covers })
                    area = area.Merge(covers);
            }

            return area;
        }
    }
}
