using Engine.Shared;
using Godot;

namespace Engine.World;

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
