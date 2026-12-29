using Godot;

namespace Engine.Ui;

/// <summary>
/// A piece of a paragraph of a message on the visor: words; or something drawn among them, of its own size (a button's key, an item's icon, a button's name),
/// and for a button's key the <paramref name="Glyph"/> the game's messages draw for the button, by its picture's path.
/// </summary>
/// <param name="Words">What it says, broken at its spaces where a line needs; not read for something drawn.</param>
/// <param name="Drawn">The node that draws it, placed on its line; null for words.</param>
/// <param name="Size">How wide and tall what is drawn is, in pixels; not read for words.</param>
/// <param name="Glyph">For a button's key, the picture the game's messages draw for the button, by its path; empty for
/// anything else.</param>
public readonly record struct BandPiece(string Words, Control? Drawn = null, Vector2I Size = default, string Glyph = "");
