using Engine.Mods;

namespace Engine.Looks;

/// <summary>A tank of energy the HUD shows, as a look that draws her energy's tanks in the game's place is handed it.</summary>
/// <param name="Full">Whether it is full, as the game would draw it now.</param>
/// <param name="X">How far across what lies within its edge begins.</param>
/// <param name="Y">How far down it begins.</param>
[ModRecord("hud_tank")]
public sealed record HudTank(bool Full, double X, double Y);
