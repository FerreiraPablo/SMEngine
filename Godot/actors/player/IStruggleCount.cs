using Engine.Input;

namespace Engine.Actors;

/// <summary>What a grip's struggles are counted on, where a game keeps the count somewhere of its own.</summary>
public interface IStruggleCount
{
    /// <summary>Counts one struggle.</summary>
    void CountStruggle();

    /// <summary>Whether the struggles counted have reached <paramref name="target"/>.</summary>
    /// <param name="target">How many struggles free the one held.</param>
    bool StrugglesReach(int target);
}
