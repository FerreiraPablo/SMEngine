using Engine.Mods;

namespace Engine.Looks;

/// <summary>The name of the area, the station or the boss the player has come to, as it shows now (<see cref="HudFacts"/>).</summary>
/// <param name="Lines">Its lines as they are now, a letter yet to settle a scrambled one or none; the line under a station's name last.</param>
/// <param name="Rules">The rules each side of it, as far as they have drawn outward; none before they begin, or where there is no room for them.</param>
/// <param name="RuleColour">The colour of its rules.</param>
/// <param name="Words">Its whole words.</param>
/// <param name="Under">The whole words of the line under a station's name, its area's; empty for any other.</param>
/// <param name="Boss">Whether it is a boss's.</param>
/// <param name="Reads">Whether it reads whole, each letter settled: a sound of it is due as it first does.</param>
/// <param name="Updates">The updates of play it has shown for.</param>
/// <param name="Lasts">The updates of play it shows for in all.</param>
/// <param name="Middle">How far across its middle is.</param>
/// <param name="Rule">How long each rule is once drawn; 0 where there is no room for them.</param>
/// <param name="TwoLines">Whether it is broken over two lines.</param>
/// <param name="UnderStrip">Whether it stands under the HUD's strip, where there is no place for it at the top.</param>
/// <param name="Takes">The rectangle it takes up, its rules wholly drawn, with a shadow under it and a clear space about it.</param>
[ModRecord("hud_name")]
public sealed record HudNaming(IReadOnlyList<HudNameLine> Lines, IReadOnlyList<LookRect> Rules, LookColour RuleColour, string Words, string Under, bool Boss, bool Reads,
    double Updates, double Lasts, double Middle, double Rule, bool TwoLines, bool UnderStrip, LookRect Takes);
