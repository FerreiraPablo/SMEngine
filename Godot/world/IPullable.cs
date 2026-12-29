using Engine.Shared;

namespace Engine.World;

/// <summary>
/// Something a line that has hold of it can pull (<see cref="Actors.LatchLine.Pull"/>): an enemy drawn toward whoever
/// holds the line, a thing of the room dragged or tugged loose. It is beside <see cref="ILatchable"/>, which says a
/// line can take hold of it at all: what is pulled answers the pull for itself, and what is not this is not pulled.
/// </summary>
public interface IPullable
{
    /// <summary>A line that has hold of it pulls it.</summary>
    /// <param name="toward">Where the line is held from, in the room, which the pull is toward.</param>
    /// <param name="by">How hard, in pixels an update: the speed whoever holds the line draws it in at.</param>
    void Pulled(PixelPosition toward, double by);
}
