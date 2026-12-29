using Engine.Mods;

namespace Engine.Looks;

/// <summary>A line of a page of words (<see cref="HudPage"/>).</summary>
/// <param name="X">How far across its left edge is.</param>
/// <param name="Y">How far down its top edge is.</param>
/// <param name="Width">How wide it is.</param>
/// <param name="Height">How high it is.</param>
/// <param name="From">How many updates after the page began to be shown the line begins to be written.</param>
[ModRecord("hud_line")]
public sealed record HudLine(double X, double Y, double Width, double Height, double From);
