using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A control on the screen (#4627): a place over play that the pointer presses, a click or a tap, for the update it is
/// pressed in, pressing the intents it stands for. What is shown over play lays them out (<see cref="GameHud"/>), and play is
/// played with what they press (<see cref="GameHud.WithControlsHeld"/>). It reads no device.
/// </summary>
public abstract partial class ScreenControl : Control
{
    /// <summary>A control the pointer and the fingers reach through, Godot's own handling of them left aside.</summary>
    protected ScreenControl() => MouseFilter = MouseFilterEnum.Ignore;

    /// <summary>
    /// The intents pressed, for the update, by the pointer pressed at <paramref name="at"/>, in this control's own
    /// coordinates.
    /// </summary>
    /// <param name="at">Where the pointer was pressed, from the control's own corner; it may be outside the control.</param>
    /// <returns>The intents; none where the control is not pressed there.</returns>
    public abstract IReadOnlySet<GameAction> PressedBy(Vector2 at);
}
