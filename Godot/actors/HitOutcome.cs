using Engine.Shared;
using Engine.Values;

namespace Engine.Actors;

/// <summary>What becomes of a hit that an answer has a rule for.</summary>
public enum HitOutcome
{
    /// <summary>It is answered as the reactions say.</summary>
    AsReactions,

    /// <summary>It takes no notice of what it hit, and goes on.</summary>
    Passes,

    /// <summary>It is spent on what it hit, with no harm and nothing shown.</summary>
    Swallowed,

    /// <summary>It is turned back the way it came.</summary>
    Turned,

    /// <summary>It lands, and does no harm.</summary>
    Nothing,
}
