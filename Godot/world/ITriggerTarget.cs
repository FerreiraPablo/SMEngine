namespace Engine.World;

/// <summary>Something a trigger, a switch or a sequence can tell to do one of the things it knows how to do, by name.</summary>
public interface ITriggerTarget
{
    /// <summary>Does the named thing. A name the target does not know is an error.</summary>
    /// <param name="what">The thing's name, one of those the target's own kind says it can be told.</param>
    void Triggered(string what);
}
