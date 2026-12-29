using System.Collections.Immutable;

namespace Engine.Shared;

/// <summary>How a hit pushes back what it hurts.</summary>
/// <param name="Speed">How far it is pushed each update.</param>
/// <param name="Updates">For how many updates.</param>
public readonly record struct HitKnockback(Pixels Speed, int Updates);
