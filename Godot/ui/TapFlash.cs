using Godot;

namespace Engine.Ui;

/// <summary>
/// A flash over a choice the player tapped on a touch screen (#4838): a light rectangle over it, fading away over a few
/// updates, so that the player sees the tap was taken. It frees itself once it has faded. A mouse's click does not flash.
/// </summary>
public partial class TapFlash : Node2D
{
    /// <summary>How many updates it fades over, and how light it is as it begins.</summary>
    public const int Updates = 12;

    /// <summary>How opaque its white is as it begins.</summary>
    private const float Lightest = 0.6f;

    /// <summary>How many updates it has left before it is gone.</summary>
    private int _left = Updates;

    /// <summary>The rectangle it flashes, in its parent's coordinates.</summary>
    public Rect2 Area { get; init; }

    /// <summary>Flashes <paramref name="area"/>, given in <paramref name="parent"/>'s coordinates, over what else it shows.</summary>
    /// <param name="parent">What the choice is shown on, which the flash is put under until it has faded.</param>
    /// <param name="area">The choice's rectangle.</param>
    public static void Over(Node parent, Rect2 area)
    {
        ArgumentNullException.ThrowIfNull(parent);
        parent.AddChild(new TapFlash { Name = "TapFlash", Area = area, ZIndex = (int)RenderingServer.CanvasItemZMax - 1 });
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (--_left <= 0)
        {
            QueueFree();
            return;
        }

        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw() => DrawRect(Area, new Color(1, 1, 1, Lightest * _left / Updates));
}
