using Engine.Core;
using Godot;
using Engine.Shared;

namespace Engine.Input;

/// <summary>Where a control laid over play stands until the player moves it (<see cref="Ui.TouchLayout"/>), and what it is.</summary>
/// <param name="Name">The control's name: the input it gives, but for a pad, and for the buttons of a scheme that is mapped.</param>
/// <param name="Words">The words on it: the name of some of the game's words, or the words themselves; empty for none.</param>
/// <param name="Shape">What it is shaped as.</param>
/// <param name="Corner">Where on the display's edge it is placed from.</param>
/// <param name="At">How far its middle is from there, across and down or up, inward, in the display's pixels.</param>
/// <param name="Size">How wide it is, and how tall but for a long one.</param>
/// <param name="Rings">For a stick, the rings drawn on it, each by its share of the stick's reach.</param>
public sealed record TouchPlace(string Name, string Words, TouchShape Shape, ScreenCorner Corner, Vector2 At, float Size, IReadOnlyList<float>? Rings = null);
