namespace Engine.Input;

/// <summary>A scheme each of whose inputs is the intent of its own name, as the menus' controls are.</summary>
/// <param name="name">The scheme's name.</param>
/// <param name="inputs">Its inputs, each named for the intent it is, in the order the player is shown them.</param>
public sealed class DirectScheme(string name, IReadOnlyList<SchemeInput> inputs) : ControlScheme
{
    /// <inheritdoc/>
    public override string Name => name;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs => inputs;

    /// <inheritdoc/>
    public override bool IsOnGameControls => true;

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        foreach (SchemeInput input in Inputs)
            intents.Give(new GameAction(input.Name), inputs[input.Name]);
    }
}
