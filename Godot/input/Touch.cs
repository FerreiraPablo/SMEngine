using Godot;

namespace Engine.Input;

/// <summary>
/// A finger on a touch screen in one update (#4814, #4846): Godot's number for it, the same for as long as it stays down,
/// and the pixel of the display it stands in.
/// </summary>
/// <param name="Finger">Godot's number for it.</param>
/// <param name="At">The pixel, in the game's pixels from the display's top left.</param>
public readonly record struct Touch(int Finger, Vector2I At);
