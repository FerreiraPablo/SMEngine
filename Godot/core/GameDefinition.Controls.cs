using Engine.Configuration;
using Engine.Ui;
using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Engine.Core;

public abstract partial class GameDefinition
{
    /// <summary>The names of the intents this game adds to the engine's own (<see cref="Engine.Input.GameAction"/>).</summary>
    [Export]
    public string[] Actions { get; set; } = [];

    /// <summary>
    /// The buttons this game's own controls are bound to until the player chooses otherwise, by the control's name
    /// and written as <see cref="Options"/> writes bindings. A control is a button of the game's own controller; an
    /// action the game puts on none of them is on its own, of the action's name. Plainly none, every action on its own.
    /// </summary>
    public virtual Dictionary<string, List<string>> StandardBindings => [];

    /// <summary>Every intent there is: the engine's own and this game's.</summary>
    public IReadOnlyList<Engine.Input.GameAction> AllActions =>
        [.. Engine.Input.GameAction.Standard, .. Actions.Select(name => new Engine.Input.GameAction(name))];

    /// <summary>
    /// What the game's schemes tell its player beside the intents, which only their settling gives (<see cref="Engine.Input.ControlScheme.Settle"/>):
    /// no intent, so that a mod may declare none of the name, and its code is told of none. Plainly none.
    /// </summary>
    public virtual IReadOnlySet<Engine.Input.GameAction> Commands => new HashSet<Engine.Input.GameAction>();

    /// <summary>The plain control scheme: each of the game's intents answered by an input of its own name.</summary>
    private Engine.Input.ControlScheme PlainScheme => _plainScheme ??= new Engine.Input.DirectScheme(
        "plain", [.. AllActions.Select(action => new Engine.Input.SchemeInput(action.Name, action.Name, []))]);

    private Engine.Input.ControlScheme? _plainScheme;

    /// <summary>
    /// The control scheme <paramref name="session"/> is played with until the player chooses another, which is the game's
    /// own and on its own controls. Plainly one that answers each intent by an input of its own name, as the scheme of
    /// play and the menus' plainly are too.
    /// </summary>
    public virtual Engine.Input.ControlScheme FirstScheme(GameSession session) => PlainScheme;

    /// <summary>The control scheme play goes by now, as the player chose it: asked each update.</summary>
    public virtual Engine.Input.ControlScheme SchemeOfPlay(GameSession session) => PlainScheme;

    /// <summary>The menus' own control scheme, which is read beside the one of play.</summary>
    public virtual Engine.Input.ControlScheme MenuScheme => PlainScheme;

    /// <summary>
    /// What the control schemes are given of the player of <paramref name="session"/> as they stand now (#5254): asked as
    /// each update's input is read, and as the player's update begins.
    /// </summary>
    public virtual Engine.Input.SchemeSituation SituationOf(GameSession session) => Engine.Input.SchemeSituation.None;
}
