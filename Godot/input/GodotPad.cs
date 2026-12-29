using Engine.Core;
using Godot;

namespace Engine.Input;

/// <summary>A controller as Godot gives it: what <see cref="ControllerInput"/> passes through, and what a layout is made from.</summary>
/// <param name="controller">Godot's number for the controller.</param>
public sealed class GodotPad(int controller) : IPadState
{
    /// <inheritdoc/>
    public bool IsPressed(int button) => Godot.Input.IsJoyButtonPressed(controller, (JoyButton)button);

    /// <inheritdoc/>
    public bool IsRawPressed(int button) => RawButtons.IsDown(controller, button);

    /// <inheritdoc/>
    public float Axis(int axis) => Godot.Input.GetJoyAxis(controller, (JoyAxis)axis);
}
