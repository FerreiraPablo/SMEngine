using Engine.Core;
using Godot;

namespace Engine.Input;

/// <summary>What a controller's buttons and axes are now, by Godot's numbers.</summary>
public interface IPadState
{
    /// <summary>Whether button <paramref name="button"/> is pressed.</summary>
    /// <param name="button">Godot's number for the button.</param>
    bool IsPressed(int button);

    /// <summary>Whether a button is pressed that comes by the controller's own number alone (<see cref="RawButtons"/>).</summary>
    /// <param name="button">The controller's own number for the button.</param>
    bool IsRawPressed(int button);

    /// <summary>Where axis <paramref name="axis"/> is.</summary>
    /// <param name="axis">Godot's number for the axis.</param>
    /// <returns>From -1 to 1, 0 at rest; right and down are more than nothing.</returns>
    float Axis(int axis);
}
