using Engine.Mods;

namespace Engine.World.Effects;

/// <summary>Where water drips from a ceiling, in the room's pixels (<see cref="SeenDrips"/>).</summary>
/// <param name="X">How far across the room it hangs.</param>
/// <param name="Y">How far down the room it hangs.</param>
[ModRecord("drip_place")]
public sealed record DripPlace(double X, double Y);
