using Engine.Shared;
using Engine.Core;

namespace Engine.Input;

/// <summary>A mirrored controller (<see cref="FaceButtons"/>) read with its face buttons where they lie.</summary>
/// <param name="given">The controller as Godot gives it, its face buttons by their letters.</param>
public sealed class FacedPad(IPadState given) : IPadState
{
    /// <inheritdoc/>
    public bool IsPressed(int button) => given.IsPressed(FaceButtons.Given(button));

    /// <inheritdoc/>
    public bool IsRawPressed(int button) => given.IsRawPressed(button);

    /// <inheritdoc/>
    public float Axis(int axis) => given.Axis(axis);
}
