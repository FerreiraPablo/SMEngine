using Engine.Mods;

namespace Engine.Looks;

/// <summary>A pause as it comes on and goes (<see cref="HudFacts"/>): the screen darkens over play, the pause screen comes out of the dark, and each goes as it came.</summary>
/// <param name="Dimmed">How far play has darkened for it, from 0 to 1: wholly while the pause screen shows.</param>
/// <param name="Shown">How far the pause screen has come out of the dark, from 0 to 1.</param>
/// <param name="Going">Whether it is going, play being gone back to, rather than coming on or shown.</param>
[ModRecord("hud_pause")]
public sealed record HudPause(double Dimmed, double Shown, bool Going);
