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

/// <summary>
/// Joins the rooms of a world by where they lie: for each stretch of a room's edge that another room of its area lies
/// against, an exit (<see cref="JoinedEdge"/>) that leads to the same stretch of the other's edge. A room lies where
/// its place on the maps says: its area, the map cell of its top-left corner, and the cells that are its own, each
/// the size its room gives a cell in its pixels. One side of a room may so lie against several rooms, each along its
/// own stretch. A game asks for it (<see cref="Core.GameDefinition.JoinsRoomsByPlace"/>).
/// </summary>
public static class WorldEdges
{
    /// <summary>The four sides, each with the way from a cell to the cell beyond it.</summary>
    private static readonly (AreaCellEdge Side, Vector2I Beyond)[] Sides =
    [
        (AreaCellEdge.Left, Vector2I.Left), (AreaCellEdge.Right, Vector2I.Right), (AreaCellEdge.Top, Vector2I.Up), (AreaCellEdge.Bottom, Vector2I.Down),
    ];

    /// <summary>The name of the exit along <paramref name="side"/> of a room whose stretch begins at the room's own cell <paramref name="first"/>.</summary>
    /// <param name="side">The side of the room.</param>
    /// <param name="first">The first cell of the stretch, from the room's top-left cell: its topmost, or its leftmost.</param>
    public static string NameOf(AreaCellEdge side, Vector2I first) => $"Edge{side}{first.X}_{first.Y}";

    /// <summary><paramref name="rooms"/>, each with the exits along its edges that where they lie gives it, after its own.</summary>
    /// <param name="rooms">What each room's file says, each room once.</param>
    /// <returns>The same rooms in the same order.</returns>
    /// <exception cref="InvalidOperationException">Two rooms of an area hold one cell, or two that lie against each other give a cell different sizes.</exception>
    public static IReadOnlyList<RoomOutline> Join(IEnumerable<RoomOutline> rooms)
    {
        ArgumentNullException.ThrowIfNull(rooms);
        List<RoomOutline> all = [.. rooms];
        var holders = new Dictionary<(string Area, Vector2I Cell), RoomOutline>();
        foreach (RoomOutline room in all.Where(room => room.Place.Area.Length > 0))
        {
            foreach (Vector2I cell in room.MapCells)
            {
                if (!holders.TryAdd((room.Place.Area, room.Place.MapCell + cell), room))
                {
                    Vector2I at = room.Place.MapCell + cell;
                    throw new InvalidOperationException(
                        $"The rooms {holders[(room.Place.Area, at)].Scene} and {room.Scene} both hold the cell at column {at.X}, row {at.Y} of the area {room.Place.Area}, and rooms joined by where they lie hold each cell once.");
                }
            }
        }

        return [.. all.Select(room => room with { Exits = [.. room.Exits, .. EdgesOf(room, holders)] })];
    }

    /// <summary>The exits along the edges of <paramref name="room"/>: one for each stretch of a side that one other room lies against.</summary>
    /// <param name="room">The room.</param>
    /// <param name="holders">The room that holds each cell of each area.</param>
    private static IEnumerable<JoinedEdge> EdgesOf(RoomOutline room, Dictionary<(string Area, Vector2I Cell), RoomOutline> holders)
    {
        if (room.Place.Area.Length == 0)
            yield break;
        Vector2I size = room.MapCellSize, origin = room.Place.MapCell * size;
        foreach ((AreaCellEdge side, Vector2I beyond) in Sides)
        {
            bool upright = side is AreaCellEdge.Left or AreaCellEdge.Right;
            // Each cell of the room with another room beyond it on this side, in order along the side.
            var against = room.MapCells
                .Select(cell => (Cell: cell, Other: holders.GetValueOrDefault((room.Place.Area, room.Place.MapCell + cell + beyond))))
                .Where(each => each.Other is not null && !ReferenceEquals(each.Other, room))
                .OrderBy(each => upright ? each.Cell.X : each.Cell.Y).ThenBy(each => upright ? each.Cell.Y : each.Cell.X)
                .ToList();
            for (int from = 0; from < against.Count;)
            {
                (Vector2I first, RoomOutline? other) = against[from];
                int count = 1;
                while (from + count < against.Count && ReferenceEquals(against[from + count].Other, other)
                    && against[from + count].Cell == first + (upright ? new Vector2I(0, count) : new Vector2I(count, 0)))
                {
                    count++;
                }

                from += count;
                if (other!.MapCellSize != size)
                {
                    throw new InvalidOperationException(
                        $"The rooms {room.Scene} and {other.Scene} lie against each other and give a map cell different sizes, {size} and {other.MapCellSize}: rooms joined by where they lie give it one.");
                }

                PixelRect area = side switch
                {
                    AreaCellEdge.Left => new PixelRect(first.X * size.X, first.Y * size.Y, 1, count * size.Y),
                    AreaCellEdge.Right => new PixelRect((first.X + 1) * size.X - 1, first.Y * size.Y, 1, count * size.Y),
                    AreaCellEdge.Top => new PixelRect(first.X * size.X, first.Y * size.Y, count * size.X, 1),
                    _ => new PixelRect(first.X * size.X, (first.Y + 1) * size.Y - 1, count * size.X, 1),
                };
                AreaCellEdge facing = side switch
                {
                    AreaCellEdge.Left => AreaCellEdge.Right,
                    AreaCellEdge.Right => AreaCellEdge.Left,
                    AreaCellEdge.Top => AreaCellEdge.Bottom,
                    _ => AreaCellEdge.Top,
                };
                Vector2I there = room.Place.MapCell + first + beyond - other.Place.MapCell;
                yield return new JoinedEdge(
                    new ExitRef(room.Scene, NameOf(side, first)), new ExitRef(other.Scene, NameOf(facing, there)),
                    PixelPosition.FromWhole(area.Left + area.Width / 2, area.Top + area.Height / 2), side, area, origin);
            }
        }
    }
}
