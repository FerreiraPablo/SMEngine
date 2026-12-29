using System.Globalization;
using System.Text.RegularExpressions;

namespace Engine.Filters;

/// <summary>One side's size of a pass: how it is set, the multiple, and the pixels for an absolute size.</summary>
/// <param name="Kind">What it is a multiple of, or that it is a number of pixels.</param>
/// <param name="Factor">How many times that size it is; not read for a number of pixels.</param>
/// <param name="Pixels">How many pixels it is; not read for a multiple.</param>
public sealed record PassScale(ScaleKind Kind, float Factor, int Pixels)
{
    /// <summary>The size along the side, given what the pass reads, what the last pass draws to, and the game's picture, along it.</summary>
    /// <param name="source">How long the side of what the pass reads is, in pixels.</param>
    /// <param name="viewport">How long the side of the game's picture on the window is, in the window's pixels.</param>
    /// <param name="original">How long the side of the game's picture is, in the game's pixels.</param>
    public int Of(int source, int viewport, int original) => Kind switch
    {
        ScaleKind.Absolute => Pixels,
        ScaleKind.Viewport => Rounded(viewport * Factor),
        ScaleKind.Original => Rounded(original * Factor),
        _ => Rounded(source * Factor),
    };

    /// <summary>A size to the nearest whole pixel, a half away from nought, and never less than one.</summary>
    /// <param name="pixels">The side multiplied out, which may fall between two pixels.</param>
    private static int Rounded(float pixels) => Math.Max(1, (int)MathF.Round(pixels, MidpointRounding.AwayFromZero));
}
