using Engine.Shared;

namespace Engine.World;

/// <summary>One of the room's objects that stands over a part of the room and covers what lies there, as a barrier does.</summary>
public interface ICover
{
    /// <summary>Whether it has finished opening, and covers nothing any more.</summary>
    bool HasOpened { get; }

    /// <summary>Whether its solid part stands over any of <paramref name="area"/>, opened or not.</summary>
    /// <param name="area">The pixels asked about, in the room.</param>
    bool Covers(PixelRect area);
}
