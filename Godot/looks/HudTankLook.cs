using Engine.Mods;

namespace Engine.Looks;

/// <summary>What the HUD draws a full tank of energy with, or an empty one: a picture, or a square.</summary>
/// <param name="Picture">Its picture, by its path, a pixel of dark edge all round it; nil for a square, which has a dark edge about it, filled for a full tank and its sides alone, a pixel wide about the dark, for an empty one.</param>
/// <param name="Width">How wide what lies within its edge is.</param>
/// <param name="Height">How high that is.</param>
/// <param name="Colour">The colour a square is drawn in; white for a picture, drawn as it is.</param>
/// <param name="Glow">The picture of the glow about its picture, by its path, which reaches two pixels past the picture's edge each way and is added to what lies beneath; nil where it brings none, and for a square.</param>
[ModRecord("hud_tank_look")]
public sealed record HudTankLook(string? Picture, double Width, double Height, LookColour Colour, string? Glow);
