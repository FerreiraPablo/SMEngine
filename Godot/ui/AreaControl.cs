using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>A control the pointer presses anywhere in its rectangle, pressing its actions: a part of the HUD (#4627).</summary>
public partial class AreaControl : ScreenControl
{
    /// <summary>The actions it presses.</summary>
    public IReadOnlySet<GameAction> Presses { get; init; } = new HashSet<GameAction>();

    /// <inheritdoc/>
    public override IReadOnlySet<GameAction> PressedBy(Vector2 at) => new Rect2(Vector2.Zero, Size).HasPoint(at) ? Presses : new HashSet<GameAction>();
}
