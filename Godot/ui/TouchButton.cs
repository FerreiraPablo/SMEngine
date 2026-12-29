using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>A button laid over play (#4814): round or long, held while a finger is on it.</summary>
/// <param name="gives">What its scheme knows it by, which it says is held or not.</param>
/// <param name="words">What is written in its middle; empty for nothing.</param>
/// <param name="size">How wide and tall it is to begin with; a round one's width is its diameter.</param>
/// <param name="round">Whether it is a circle, on which a finger must lie within it, and not a rectangle.</param>
/// <param name="look">The lettering its words are in.</param>
public partial class TouchButton(string gives, string words, Vector2 size, bool round, TouchLook look) : TouchControl(size)
{
    /// <summary>How tall a long button is.</summary>
    private const int LongHeight = 18;

    /// <summary>A long button's size with <paramref name="words"/> on it: <paramref name="width"/> wide, or wider where they need it.</summary>
    /// <param name="look">The lettering they are in.</param>
    /// <param name="words">What is to be written on it, whose letters are counted.</param>
    /// <param name="width">The narrowest it may be, as its scheme has it.</param>
    public static Vector2 LongSize(TouchLook look, string words, float width)
    {
        ArgumentNullException.ThrowIfNull(look);
        ArgumentNullException.ThrowIfNull(words);
        return new Vector2(Math.Max(width, look.SizeOf(words).X + 8), LongHeight);
    }

    /// <summary>Whether a finger is on it, as it was last read and is drawn.</summary>
    private bool _held;

    /// <inheritdoc/>
    public override void _Ready() => AddChild(look.Words(this, words));

    /// <inheritdoc/>
    public override IEnumerable<(string Name, InputState State)> Read(IReadOnlyList<(int Finger, Vector2 At)> fingers)
    {
        ArgumentNullException.ThrowIfNull(fingers);
        bool held = fingers.Any(finger => On(finger.At));
        if (held != _held)
        {
            _held = held;
            QueueRedraw();
        }

        return [(gives, new InputState(held, false))];
    }

    /// <summary>Whether <paramref name="at"/> is on the button.</summary>
    /// <param name="at">Where a finger stands, from the button's own top left.</param>
    private bool On(Vector2 at) => round ? at.DistanceTo(Size / 2) <= Size.X / 2 : new Rect2(Vector2.Zero, Size).HasPoint(at);

    /// <inheritdoc/>
    public override void _Draw()
    {
        Color fill = _held ? TouchLook.Held : TouchLook.Rest;
        if (round)
        {
            DrawCircle(Size / 2, Size.X / 2, fill);
            DrawArc(Size / 2, Size.X / 2 - 0.5f, 0, Mathf.Tau, 32, TouchLook.Outline);
            return;
        }

        DrawRect(new Rect2(Vector2.Zero, Size), fill);
        DrawRect(new Rect2(new Vector2(0.5f, 0.5f), Size - Vector2.One), TouchLook.Outline, filled: false);
    }
}
