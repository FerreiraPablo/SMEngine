using Engine.Mods;

namespace Engine.Looks;

/// <summary>How far a part of the HUD lies from its place (how far the HUD has moved), in whole pixels.</summary>
/// <param name="X">How far across.</param>
/// <param name="Y">How far down.</param>
[ModRecord("hud_shift")]
public sealed record HudShift(double X, double Y);
