using Engine.Mods;

namespace Engine.Looks;

/// <summary>The place at the top of the display for what the HUD shows now and then (<see cref="HudFacts"/>).</summary>
/// <param name="X">How far across its middle is.</param>
/// <param name="Y">How far down it begins.</param>
/// <param name="UnderMap">Whether it is the place under the map, the icons of what is carried having the display's middle.</param>
[ModRecord("hud_top")]
public sealed record HudTop(double X, double Y, bool UnderMap);
