using Godot;

namespace Engine.Content;

/// <summary>
/// How a picture is turned over or around (#4749), as flags done in this order: its rows and columns swapped, then
/// flipped top for bottom, then flipped left for right. Their eight mixes are every chain of flips and rotations: a
/// quarter clockwise is <see cref="SwapAxes"/> and <see cref="FlipX"/>, a quarter anticlockwise <see cref="SwapAxes"/>
/// and <see cref="FlipY"/>, half round both flips. A picture is stored once for all its turns, and each name is listed
/// with the turn that makes what it shows from the file, as its number (<see cref="PictureNames"/>), which the library
/// turns it by as it reads it.
/// </summary>
[Flags]
public enum PictureTurn
{
    /// <summary>As it is.</summary>
    None = 0,

    /// <summary>Flipped left for right.</summary>
    FlipX = 1,

    /// <summary>Flipped top for bottom.</summary>
    FlipY = 2,

    /// <summary>Its rows made its columns: flipped over the diagonal from its top left corner.</summary>
    SwapAxes = 4,
}
