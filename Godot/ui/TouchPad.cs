using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>A d-pad laid over play (#4814): pushed any of eight ways from its middle, it holds the player's directions that way.</summary>
/// <param name="size">How wide and tall it is to begin with, half of which is how far each arm of the cross reaches.</param>
public partial class TouchPad(float size) : TouchControl(new Vector2(size, size))
{
    /// <summary>How near its middle a finger holds nothing, and how wide each arm of the cross is, as shares of its reach.</summary>
    private const float Still = 5 / 34f, ArmShare = 22 / 34f;

    /// <summary>The way it is pushed, as it was last read and is drawn: eighths of a turn, none right and turning upward; null while it is not pushed.</summary>
    private int? _way;

    /// <summary>The finger that pushes it, kept however far off it moves.</summary>
    private readonly KeptFinger _kept = new();

    /// <inheritdoc/>
    /// <remarks>Pushed by the finger that came onto it, however far it moves off it without letting go (#4846).</remarks>
    public override IEnumerable<(string Name, InputState State)> Read(IReadOnlyList<(int Finger, Vector2 At)> fingers)
    {
        ArgumentNullException.ThrowIfNull(fingers);
        Vector2 middle = Size / 2;
        float reach = Size.X / 2;
        int? way = _kept.Of(fingers, middle, reach * 1.25f) is { } finger && finger.DistanceTo(middle) >= reach * Still ? TouchWays.Of(finger - middle) : null;
        if (way != _way)
        {
            _way = way;
            QueueRedraw();
        }

        GameAction[] held = way is { } pushed ? [.. TouchWays.Directions(pushed)] : [];
        return GameAction.Directions.Select(direction => (direction.Name, new InputState(held.Contains(direction), false)));
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        float reach = Size.X / 2, arm = reach * ArmShare, half = arm / 2;
        var across = new Rect2(0, reach - half, 2 * reach, arm);
        var down = new Rect2(reach - half, 0, arm, 2 * reach);
        DrawRect(across, TouchLook.Rest);
        DrawRect(new Rect2(down.Position, new Vector2(arm, reach - half)), TouchLook.Rest);
        DrawRect(new Rect2(down.Position + new Vector2(0, reach + half), new Vector2(arm, reach - half)), TouchLook.Rest);
        DrawPolyline(
        [
            new(reach - half, 0.5f), new(reach + half, 0.5f), new(reach + half, reach - half), new(2 * reach - 0.5f, reach - half),
            new(2 * reach - 0.5f, reach + half), new(reach + half, reach + half), new(reach + half, 2 * reach - 0.5f), new(reach - half, 2 * reach - 0.5f),
            new(reach - half, reach + half), new(0.5f, reach + half), new(0.5f, reach - half), new(reach - half, reach - half), new(reach - half, 0.5f),
        ], TouchLook.Outline);
        if (_way is { } way)
        {
            Vector2 toward = new Vector2(Mathf.Cos(way * Mathf.Pi / 4), -Mathf.Sin(way * Mathf.Pi / 4)) * (reach - half);
            DrawCircle(Size / 2 + toward, half, TouchLook.Held);
        }
    }
}
