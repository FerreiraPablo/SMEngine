namespace Engine.Content;

/// <summary>
/// One part of a picture drawn from parts: the picture drawn, stored in a file, where its corner lies from the
/// whole's in the game's pixels, the turn it is drawn by on top of its own, and the piece of the picture it is, all of it
/// when null.
/// </summary>
/// <param name="Picture">The name of the picture drawn.</param>
/// <param name="At">Where its top left corner lies from the whole's, in the game's pixels.</param>
/// <param name="Turn">The turn it is drawn by, on top of the one that makes it from its file.</param>
/// <param name="From">The piece of it that is drawn, in the game's pixels; null for all of it.</param>
public sealed record PicturePart(string Picture, Godot.Vector2I At, PictureTurn Turn, Godot.Rect2I? From);
