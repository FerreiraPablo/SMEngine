using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// A way out along an edge of a room that the world's index makes from where the rooms lie
/// (<see cref="WorldEdges"/>): a stretch of the edge another room lies against, which leads to the same stretch of that
/// room's edge. No room's file names it. A room set up in a world joined so is given an exit for each of its own
/// (<see cref="Room.Setup"/>), and whoever passes through one arrives at the same place along the edge
/// (<see cref="ArrivalFrom"/>).
/// </summary>
/// <param name="Ref">The exit: its room, and the name it is given there.</param>
/// <param name="LeadsTo">The edge of the room lying against it.</param>
/// <param name="ArrivalPoint">Where someone arriving through it with no place of their own is put: the middle of the stretch.</param>
/// <param name="Side">The side of its room it lies along.</param>
/// <param name="Area">The region of its room it covers: the stretch of the edge, a pixel deep, inside the room.</param>
/// <param name="Origin">Where its room's top-left corner lies in its area, in pixels: its place on the maps times a cell's size.</param>
public sealed record JoinedEdge(ExitRef Ref, ExitRef? LeadsTo, PixelPosition ArrivalPoint, AreaCellEdge Side, PixelRect Area, Vector2I Origin)
    : AuthoredExit(Ref, LeadsTo, ArrivalPoint)
{
    /// <summary>
    /// Where someone who left the room lying against this edge arrives in this edge's room: at the same place of the
    /// world, their body brought just inside the edge.
    /// </summary>
    /// <param name="left">The edge they left by, in the other room.</param>
    /// <param name="at">Where they were in the room left.</param>
    /// <param name="body">Their body in the room left, in its pixels.</param>
    /// <returns>Their place in this edge's room.</returns>
    public PixelPosition ArrivalFrom(JoinedEdge left, PixelPosition at, PixelRect body)
    {
        ArgumentNullException.ThrowIfNull(left);
        int x = at.X.Whole + left.Origin.X - Origin.X, y = at.Y.Whole + left.Origin.Y - Origin.Y;
        switch (Side)
        {
            case AreaCellEdge.Left:
                x = Area.Left - (body.Left - at.X.Whole);
                break;
            case AreaCellEdge.Right:
                x = Area.Right - (body.Right - at.X.Whole);
                break;
            case AreaCellEdge.Top:
                y = Area.Top - (body.Top - at.Y.Whole);
                break;
            case AreaCellEdge.Bottom:
                y = Area.Bottom - (body.Bottom - at.Y.Whole);
                break;
        }

        return new PixelPosition(at.X.WithWhole(x), at.Y.WithWhole(y));
    }
}
