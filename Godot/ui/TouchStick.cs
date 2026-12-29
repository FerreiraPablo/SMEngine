using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>A stick laid over play (#4814): how far a finger pulls it from its middle and which way, as shares of its reach, with the rings its scheme says drawn on it.</summary>
/// <param name="gives">What its scheme knows it by, which it says is pulled so far.</param>
/// <param name="size">How wide and tall it is to begin with, half of which is its reach.</param>
/// <param name="rings">How far out each ring is drawn, as shares of its reach; its edge is drawn besides.</param>
public partial class TouchStick(string gives, float size, IReadOnlyList<float> rings) : TouchControl(new Vector2(size, size))
{
    /// <summary>How large the knob is drawn, as a share of the stick's reach.</summary>
    private const float Knob = 9 / 44f;

    /// <summary>Where the finger on it stands, as it is drawn; none while none is.</summary>
    private Vector2? _knob;

    /// <summary>The finger that pulls it, kept however far off it moves.</summary>
    private readonly KeptFinger _kept = new();

    /// <inheritdoc/>
    /// <remarks>Pulled by the finger that came onto it, however far it moves off it without letting go (#4846); one beyond its reach pulls it all the way.</remarks>
    public override IEnumerable<(string Name, InputState State)> Read(IReadOnlyList<(int Finger, Vector2 At)> fingers)
    {
        ArgumentNullException.ThrowIfNull(fingers);
        Vector2 middle = Size / 2;
        float reach = Size.X / 2;
        Vector2? finger = _kept.Of(fingers, middle, reach * 1.5f);
        if (finger != _knob)
        {
            _knob = finger;
            QueueRedraw();
        }

        Vector2 pull = finger is { } on ? ((on - middle) / reach).LimitLength(1) : Vector2.Zero;
        return [(gives, new InputState(finger is not null, false, pull.X, pull.Y))];
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        Vector2 middle = Size / 2;
        float reach = Size.X / 2;
        DrawCircle(middle, reach, TouchLook.Rest);
        foreach (float ring in rings.Append(1))
            DrawArc(middle, ring * reach - 0.5f, 0, Mathf.Tau, 48, TouchLook.Outline);
        if (_knob is { } knob)
            DrawCircle(middle + (knob - middle).LimitLength(reach), reach * Knob, TouchLook.Held);
    }
}
