namespace Engine.Input;

/// <summary>
/// The intents a control scheme answers in an update: those held and those newly pressed. One answered and not held says no
/// more than one not answered.
/// </summary>
public sealed class SchemeIntents
{
    /// <summary>The intents held and those newly pressed, as they have been given so far.</summary>
    private readonly HashSet<GameAction> _held = [], _pressed = [];

    /// <summary>The intents held.</summary>
    public IReadOnlySet<GameAction> Held => _held;

    /// <summary>The intents newly pressed.</summary>
    public IReadOnlySet<GameAction> Pressed => _pressed;

    /// <summary>How far each intent given by a push is pushed.</summary>
    private readonly Dictionary<GameAction, Push> _pushes = [];

    /// <summary>How far each intent is pushed that an input pushed some way answers (<see cref="GameInput.PushOf"/>).</summary>
    public IReadOnlyDictionary<GameAction, Push> Pushes => _pushes;

    /// <summary>
    /// Answers <paramref name="intent"/> as <paramref name="state"/> has it. Answered more than once, it is held where any answer
    /// holds it, and pushed as the first that is pushed.
    /// </summary>
    /// <param name="intent">What the player means to do.</param>
    /// <param name="state">Whether it is held and whether it is newly pressed, and how far it is pushed, which only one held is.</param>
    public void Give(GameAction intent, InputState state)
    {
        if (state.Held)
        {
            _held.Add(intent);
            if (Push.Of(state) is var push && push != Push.None)
                _pushes.TryAdd(intent, push);
        }

        if (state.Pressed)
            _pressed.Add(intent);
    }
}
