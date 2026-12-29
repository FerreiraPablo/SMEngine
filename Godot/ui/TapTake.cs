using Godot;

namespace Engine.Ui;

/// <summary>
/// A menu's take of a choice asked for by a tap (#4838), put off while the choice flashes, so that the player sees what
/// they tapped before the menu acts on it; a click takes at once. A menu asks it once an update.
/// </summary>
public sealed class TapTake
{
    /// <summary>How many updates are left before a tap's take is due; 0 while none waits.</summary>
    private int _left;

    /// <summary>
    /// Whether the menu takes its choice this update: one the pointer takes now that is no tap (<paramref name="takes"/>,
    /// <paramref name="tapped"/>), or one a tap took, its flash played out. A tap's take begins the flash
    /// (<paramref name="flash"/>) and waits it out.
    /// </summary>
    /// <param name="takes">Whether a choice is taken this update, by the pointer (<see cref="Input.Pointer.Asks"/>).</param>
    /// <param name="tapped">Whether the pointer's press was a tap on a touch screen.</param>
    /// <param name="flash">Flashes the choice; called only as a tap takes one.</param>
    public bool Taken(bool takes, bool tapped, Action flash)
    {
        ArgumentNullException.ThrowIfNull(flash);
        bool due = _left > 0 && --_left == 0;
        if (!takes || !tapped)
            return takes || due;
        flash();
        _left = TapFlash.Updates;
        return due;
    }
}
