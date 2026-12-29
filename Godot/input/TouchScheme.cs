using Engine.Core;
using Godot;
using Engine.Shared;

namespace Engine.Input;

/// <summary>
/// A way to play by a touch screen (#4814, #5088): a control scheme with controls of its own laid over play
/// (<see cref="Ui.TouchOverlay"/>). It is read beside the scheme the player's buttons go by, and what both want is wanted.
/// </summary>
public abstract class TouchScheme : ControlScheme
{
    /// <summary>The controls it lays over play.</summary>
    public abstract IReadOnlyList<TouchPlace> Screen { get; }

    /// <summary>Whether the player puts what they like on its buttons, on a page of the game's that maps them.</summary>
    public virtual bool IsMapped => false;

    /// <summary>The inputs its control <paramref name="control"/> gives now, as <paramref name="session"/>'s player has them: the one of its own name, unless it is mapped.</summary>
    /// <param name="session">The game, for the player's settings.</param>
    /// <param name="control">The control's name (<see cref="TouchPlace.Name"/>).</param>
    public virtual IEnumerable<string> InputsOf(GameSession session, string control) => [control];
}
