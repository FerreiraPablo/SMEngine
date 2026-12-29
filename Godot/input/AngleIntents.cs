using Engine.Actors;
using Engine.Shared;

namespace Engine.Input;

/// <summary>The two intents an aim's diagonal is asked by.</summary>
/// <param name="Up">The one that aims up at an angle.</param>
/// <param name="Down">The one that aims down at an angle.</param>
public readonly record struct AngleIntents(GameAction Up, GameAction Down);
