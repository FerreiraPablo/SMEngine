using System.Globalization;
using System.Text.RegularExpressions;
using Engine.Scripting;

namespace Engine.Content;

/// <summary>A mod that cannot be played with as it is, whatever its files hold: it lacks what it needs.</summary>
/// <param name="failure">What is wrong with it, told in the game's own words.</param>
public sealed class ModException(ModFailure failure) : Exception($"{failure.Name}: {failure.Words?.Name} {string.Join(", ", (failure.Words?.Given ?? []).Select(given => given.Item2))}")
{
    /// <summary>What is wrong with it.</summary>
    public ModFailure Failure { get; } = failure;
}
