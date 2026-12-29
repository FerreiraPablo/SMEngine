using Engine.Mods;

namespace Engine.Looks;

/// <summary>The player's death as it is played (<see cref="HudFacts"/>), by the updates of the game: the look clock holds through most of it.</summary>
/// <param name="PlayedFor">The updates since their energy ran out: 1 as the first of them is shown.</param>
/// <param name="EndingFor">The updates since they began to go, as what they wear breaks up, no longer counted once they
/// are gone; nil until they do.</param>
[ModRecord("hud_death")]
public sealed record HudDeath(double PlayedFor, double? EndingFor);
