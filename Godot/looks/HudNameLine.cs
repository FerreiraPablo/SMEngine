using Engine.Mods;

namespace Engine.Looks;

/// <summary>A line of a name on the HUD (<see cref="HudNaming"/>).</summary>
/// <param name="Text">Its words as they are now.</param>
/// <param name="X">How far across they begin.</param>
/// <param name="Y">How far down their top lies.</param>
/// <param name="Lettering">The lettering they are written in, by its data file, as a pen takes it (<c>pen:words</c>).</param>
/// <param name="Colour">Their colour.</param>
[ModRecord("hud_name_line")]
public sealed record HudNameLine(string Text, double X, double Y, string Lettering, LookColour Colour);
