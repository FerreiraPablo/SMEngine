using Engine.Mods;

namespace Engine.Looks;

/// <summary>An item's icon on the HUD (<see cref="HudFacts"/>).</summary>
/// <param name="X">How far across its left edge is.</param>
/// <param name="Y">How far down its top edge is.</param>
/// <param name="Width">How wide it is.</param>
/// <param name="Height">How high it is.</param>
/// <param name="Counted">Whether a count of it stands under it.</param>
[ModRecord("hud_item")]
public sealed record HudItem(double X, double Y, double Width, double Height, bool Counted);
