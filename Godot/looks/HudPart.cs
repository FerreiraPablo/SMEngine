using Engine.Mods;

namespace Engine.Looks;

/// <summary>A part of what the HUD always shows (<see cref="HudFacts"/>).</summary>
/// <param name="X">How far across its left edge is.</param>
/// <param name="Y">How far down its top edge is.</param>
/// <param name="Width">How wide it is.</param>
/// <param name="Height">How high it is.</param>
/// <param name="Glows">Whether what is drawn in it brings a glow of its own.</param>
[ModRecord("hud_part")]
public sealed record HudPart(double X, double Y, double Width, double Height, bool Glows);
