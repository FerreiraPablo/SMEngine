using Engine.Shared;

namespace Engine.World;

/// <summary>
/// One of the room's objects that is struck as the room's blocks are, by what strikes the blocks where it lies: one
/// struck takes one of the room's object places for one turn.
/// </summary>
public interface IStruckWithBlocks
{
    /// <summary>Whether <paramref name="hit"/>, striking the room's blocks in <paramref name="square"/>, strikes it.</summary>
    /// <param name="hit">What strikes, of which only the kinds count.</param>
    /// <param name="square">Where it strikes, in the room's pixels.</param>
    bool IsStruckBy(Hit hit, PixelRect square);
}
