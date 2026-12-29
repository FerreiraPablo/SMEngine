namespace Engine.Input;

/// <summary>
/// A way to play with the controls (#5088): it says which inputs it has, and each update turns what they are doing into
/// intents (<see cref="GameAction"/>), which is all that the rest of the game reads. It may keep state of its own from one
/// update to the next, and knows nothing of the game: not what the player has, nor where they stand. The game's own and a
/// mod's are the same to whatever reads them.
/// </summary>
public abstract class ControlScheme
{
    /// <summary>The folder of the assets tree mods' schemes are in, their data and their code: what is there changes how the game is asked, and nothing of play.</summary>
    public const string Folder = "controls";

    /// <summary>The scheme's name, which the settings choose it by and the player's buttons for it are kept under.</summary>
    public abstract string Name { get; }

    /// <summary>Its inputs, in the order the player is shown them.</summary>
    public abstract IReadOnlyList<SchemeInput> Inputs { get; }

    /// <summary>
    /// Whether its inputs are on the controls of the game's own controller, which the options have always kept
    /// (<see cref="Core.Options.Bindings"/>), and not on buttons kept for this scheme alone.
    /// </summary>
    public virtual bool IsOnGameControls => false;

    /// <summary>
    /// The name the buttons of its input <paramref name="input"/> are kept under among those the options have always kept
    /// (<see cref="Core.Options.Bindings"/>), for a scheme that is on them (<see cref="IsOnGameControls"/>): the input's
    /// own, unless the scheme keeps its inputs' buttons under other names.
    /// </summary>
    /// <param name="input">The input's name.</param>
    public virtual string SharedNameOf(string input) => input;

    /// <summary>Whether it has an input named <paramref name="name"/>.</summary>
    /// <param name="name">The input's name.</param>
    public bool Has(string name) => Inputs.Any(input => input.Name == name);

    /// <summary>
    /// One update: answers in <paramref name="intents"/> what the player wants, by what <paramref name="inputs"/> are doing
    /// and the player's <paramref name="situation"/> as the update's input is read. Called once an update while the scheme
    /// is in use.
    /// </summary>
    /// <param name="inputs">What each of the scheme's inputs is doing.</param>
    /// <param name="situation">How the player stands; <see cref="SchemeSituation.None"/> with no player.</param>
    /// <param name="intents">What the scheme answers into (<see cref="SchemeIntents.Give"/>).</param>
    public abstract void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents);

    /// <summary>
    /// The commands of an update of play (#5254): what the player intends by <paramref name="intents"/>, the scheme's
    /// answer with any other laid over it, in the player's <paramref name="situation"/> as their update begins and with
    /// the player's configuration, settled into what the player is to do. Asked once each played update, of the scheme
    /// play is in. A scheme each of whose intents is a command gives them as they are.
    /// </summary>
    /// <param name="intents">The update's intents.</param>
    /// <param name="situation">How the player stands as their update begins.</param>
    /// <returns>The commands; <paramref name="intents"/> itself unless the scheme says otherwise.</returns>
    public virtual GameInput Settle(GameInput intents, SchemeSituation situation) => intents;
}
