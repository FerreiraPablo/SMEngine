using Godot;

namespace Engine.Actors.Components;

/// <summary>
/// A limb taken from another picture to be drawn in a bent one (<see cref="PictureBend.From"/>). Its places are in that
/// picture's own pixels from its top-left corner, measured to pixels' edges. Its colours and surface are drawn; whatever
/// maps it has (what glows of it) are not.
/// </summary>
/// <param name="Picture">The picture it is taken from, by its path in the tree.</param>
/// <param name="Joint">Where in that picture it turns about, which is laid on the bent picture's joint.</param>
/// <param name="Limb">The corners of the shape the limb lies in there, in order round it.</param>
/// <param name="Mirrored">Whether it is mirrored left to right about its joint before it is turned.</param>
public sealed record PictureLimb(string Picture, Vector2 Joint, Vector2[] Limb, bool Mirrored);
