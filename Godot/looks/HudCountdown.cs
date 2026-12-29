using Engine.Mods;

namespace Engine.Looks;

/// <summary>An escape's countdown as the HUD shows it (<see cref="HudFacts"/>).</summary>
/// <param name="X">How far across its left edge is.</param>
/// <param name="Y">How far down its top edge is.</param>
/// <param name="Width">How wide it is.</param>
/// <param name="Height">How high it is.</param>
/// <param name="ShownFor">The updates of play since it came up.</param>
/// <param name="Left">What is left of it, in hundredths of a second.</param>
/// <param name="Bright">How many times as bright as it is it shows: more than 1 for a moment on each new second.</param>
[ModRecord("hud_countdown")]
public sealed record HudCountdown(double X, double Y, double Width, double Height, double ShownFor, double Left, double Bright);
