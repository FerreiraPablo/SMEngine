using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>
/// The finger a control pushed from its middle keeps (#4846): the one that came onto it, kept for as long as it stays down,
/// however far from the control it then moves, so that a finger slid off the stick without letting go still steers.
/// </summary>
internal sealed class KeptFinger
{
    /// <summary>The number of the finger kept; null while none is.</summary>
    private int? _finger;

    /// <summary>
    /// Where the finger kept stands; with none kept, the one nearest <paramref name="middle"/> within
    /// <paramref name="reach"/> of it, kept from now; none where there is neither.
    /// </summary>
    /// <param name="fingers">Every finger now on the screen, among which the one kept is looked for by its number.</param>
    /// <param name="middle">The control's middle, in the coordinates the fingers are given in.</param>
    /// <param name="reach">How far from there a finger may come down and still be taken, which may be past the control's edge.</param>
    public Vector2? Of(IReadOnlyList<(int Finger, Vector2 At)> fingers, Vector2 middle, float reach)
    {
        foreach ((int finger, Vector2 at) in fingers)
        {
            if (finger == _finger)
                return at;
        }

        _finger = null;
        float nearest = reach;
        Vector2? found = null;
        foreach ((int finger, Vector2 at) in fingers)
        {
            if (at.DistanceTo(middle) > nearest)
                continue;
            (_finger, nearest, found) = (finger, at.DistanceTo(middle), at);
        }

        return found;
    }
}
