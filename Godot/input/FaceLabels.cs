using Engine.Shared;
using Engine.Core;

namespace Engine.Input;

/// <summary>What a controller's face buttons are labelled: the letters or shapes printed on them, by family.</summary>
public enum FaceLabels
{
    /// <summary>
    /// Whichever the controller's name and this platform's reading of the buttons suggest (<see cref="FaceButtons.Resolve"/>):
    /// Xbox's or PlayStation's for a controller named as one; otherwise Nintendo's where Godot reads the buttons by their
    /// letters, as Android's handhelds are labelled, and Xbox's elsewhere. The default.
    /// </summary>
    Default,

    /// <summary>A at the bottom, B to the right, X to the left, Y at the top.</summary>
    Xbox,

    /// <summary>Xbox's, its glyphs in Xbox's colours: A green, B red, X blue, Y yellow.</summary>
    XboxColoured,

    /// <summary>A to the right, B at the bottom, X at the top, Y to the left, as Nintendo's pads have them.</summary>
    Nintendo,

    /// <summary>Cross at the bottom, circle to the right, square to the left, triangle at the top.</summary>
    PlayStation,
}
