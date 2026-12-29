using System.Globalization;
using System.Text.RegularExpressions;

namespace Engine.Filters;

/// <summary>How a pass's size is set along one side, as RetroArch's presets name the ways.</summary>
public enum ScaleKind
{
    /// <summary>A multiple of what the pass reads: the pass before it, or the game's picture for the first.</summary>
    Source,

    /// <summary>A multiple of what the last pass draws to: the window's picture of the game.</summary>
    Viewport,

    /// <summary>A number of pixels.</summary>
    Absolute,

    /// <summary>A multiple of the game's picture.</summary>
    Original,
}
