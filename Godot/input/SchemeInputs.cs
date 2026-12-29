namespace Engine.Input;

/// <summary>What each input of a control scheme is doing in an update, by name: one nothing was read for does nothing.</summary>
/// <param name="states">What each input read is doing, by its name.</param>
public sealed class SchemeInputs(IReadOnlyDictionary<string, InputState> states)
{
    /// <summary>What the input named <paramref name="name"/> is doing.</summary>
    /// <param name="name">The input's name, as the scheme names it (<see cref="SchemeInput.Name"/>).</param>
    public InputState this[string name] => states.GetValueOrDefault(name);
}
