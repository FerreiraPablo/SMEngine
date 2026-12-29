using Engine.Mods;

namespace Engine.Looks;

/// <summary>A figure of her energy the HUD writes, as a look is told of it: the game writes the figures, at rest and as they roll.</summary>
/// <param name="Shows">The figure, from 0 to 9.</param>
/// <param name="X">How far across the figure begins, its dark edge left out.</param>
/// <param name="Y">How far down it begins.</param>
/// <param name="Colour">The colour it is drawn in.</param>
[ModRecord("hud_figure")]
public sealed record HudFigure(int Shows, double X, double Y, LookColour Colour);
