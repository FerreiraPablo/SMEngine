using Engine.Core;
using Godot;
using Engine.Shared;

namespace Engine.Input;

/// <summary>What an intent is newly asked for by: held now and not in the update before. For a scheme whose answers are no input's own.</summary>
public sealed class HeldIntents
{
    /// <summary>The intents held in the update before.</summary>
    private HashSet<GameAction> _before = [];

    /// <summary>Answers each of <paramref name="now"/> in <paramref name="intents"/>, held, and newly pressed where it was not held in the update before.</summary>
    /// <param name="intents">What the player wants, which the answers are written into.</param>
    /// <param name="now">The intents held on this update.</param>
    public void Give(SchemeIntents intents, IEnumerable<GameAction> now)
    {
        ArgumentNullException.ThrowIfNull(intents);
        HashSet<GameAction> held = [.. now];
        foreach (GameAction intent in held)
            intents.Give(intent, new InputState(Held: true, Pressed: !_before.Contains(intent)));
        _before = held;
    }
}
