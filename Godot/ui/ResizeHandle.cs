using Engine.Core;
using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>The outline about the control chosen on <see cref="TouchLayoutScreen"/>, and the handle it is resized by.</summary>
public partial class ResizeHandle : Node2D
{
    /// <summary>How far the handle reaches from its middle.</summary>
    public const int Radius = 6;

    /// <summary>Where the outline is drawn: the place and size of the control chosen.</summary>
    private Rect2 _around;

    /// <summary>Whether a finger has hold of the handle, which is then drawn white.</summary>
    private bool _held;

    /// <summary>The colour of both; the handle is white while a finger has hold of it.</summary>
    public Color Colour { get; set; } = TouchLook.Outline;

    /// <summary>Where the handle's middle is.</summary>
    public Vector2 At { get; private set; }

    /// <summary>Shows the outline about <paramref name="around"/> and the handle at <paramref name="at"/>, brighter while <paramref name="held"/>.</summary>
    /// <param name="around">The place and size of the control chosen, in the display's pixels.</param>
    /// <param name="at">Where the handle's middle is.</param>
    /// <param name="held">Whether a finger has hold of the handle.</param>
    public void Show(Rect2 around, Vector2 at, bool held)
    {
        if ((_around, At, _held) == (around, at, held))
            return;
        (_around, At, _held) = (around, at, held);
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        DrawRect(new Rect2(_around.Position + new Vector2(0.5f, 0.5f), _around.Size - Vector2.One), Colour, filled: false);
        DrawCircle(At, Radius, _held ? Colors.White : Colour);
    }
}
