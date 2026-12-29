using System.Threading;
using System.Threading.Tasks;
using Engine.Content;
using Engine.Json;
using Engine.Scripting;

namespace Engine.Mods;

/// <summary>Chance drawn from a seed (#5242, <c>random</c>): the same seed draws the same numbers, in the same order.</summary>
/// <param name="seed">What its numbers are drawn from.</param>
[ModKind("random")]
public sealed partial class ModeRandom(int seed)
{
    /// <summary>What the numbers are drawn from, moved on by each draw.</summary>
    private readonly Random _random = new(seed);

    /// <summary>A whole number from 0 up to, and not, <paramref name="count"/>.</summary>
    /// <param name="count">How many numbers there are to draw from, 1 or more.</param>
    /// <returns>The number drawn.</returns>
    [ForMods]
    private int Below(int count) => count >= 1 ? _random.Next(count) : throw new ArgumentException($"A number is drawn from 1 or more, and {count} were given.");
}
