using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>
/// How the controls laid over play are drawn (#4814): light outlines and fills, brighter while held, and the words on
/// them in a lettering that is the game's.
/// </summary>
public abstract class TouchLook
{
    /// <summary>A control's outline, its fill at rest, and its fill while held.</summary>
    public static readonly Color Outline = new(1, 1, 1, 0.55f), Rest = new(1, 1, 1, 0.12f), Held = new(1, 1, 1, 0.38f);

    /// <summary>How wide and tall <paramref name="words"/> are in the lettering, in pixels.</summary>
    /// <param name="words">What is written, on one line.</param>
    public abstract Vector2I SizeOf(string words);

    /// <summary><paramref name="words"/> in the lettering, to be placed by their top left corner.</summary>
    /// <param name="words">What they say, on one line.</param>
    public abstract Control Write(string words);

    /// <summary>Words in the lettering, in the middle of <paramref name="control"/> and kept there as it is resized (#5084).</summary>
    /// <param name="control">What the words are centred on, now and each time its size changes; they are not made its child here.</param>
    /// <param name="words">What they say, on one line.</param>
    public Control Words(Control control, string words)
    {
        ArgumentNullException.ThrowIfNull(control);
        Control label = Write(words);
        Vector2I size = SizeOf(words);
        Centre();
        control.Resized += Centre;
        return label;

        void Centre() => label.Position = new Vector2(((int)control.Size.X - size.X) / 2, ((int)control.Size.Y - size.Y) / 2);
    }
}
