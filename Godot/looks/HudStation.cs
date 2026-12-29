using Engine.Mods;

namespace Engine.Looks;

/// <summary>A station of the room (<see cref="HudFacts"/>), in the room's pixels.</summary>
/// <param name="Does">What it does once it has worked: saves the game, reveals the area's map, or refills what the player carries.</param>
/// <param name="Refills">The amounts it fills, each by its name, as <c>rockets</c>; none for one that refills
/// nothing.</param>
/// <param name="X">How far across the room its left edge is.</param>
/// <param name="Y">How far down the room its top edge is.</param>
/// <param name="Width">How wide it is.</param>
/// <param name="Height">How high it is.</param>
[ModRecord("hud_station")]
public sealed record HudStation(World.Objects.Station.Does Does, IReadOnlyList<string> Refills, double X, double Y, double Width, double Height);
