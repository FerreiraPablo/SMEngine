using Godot;

namespace Engine.Filters;

/// <summary>A mode that may be shown on a television's tube of old (<see cref="CrtFilter"/>) in place of the player's filter.</summary>
public interface IShownOnCrt
{
    /// <summary>Whether it is shown on the tube now.</summary>
    bool ShownOnCrt { get; }

    /// <summary>What is reflected on the tube's glass now, over all the tube shows; null for nothing.</summary>
    GlassReflection? Reflection { get; }
}
