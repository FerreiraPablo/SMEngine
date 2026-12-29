namespace Engine.Core;

/// <summary>
/// A mode with something that goes on whatever covers it, as a fade of the whole screen goes on: called on every
/// update a message laid over it plays, before the message's own part of it.
/// </summary>
public interface IStepsCovered
{
    /// <summary>Plays what of this mode goes on under the message that covers it.</summary>
    void StepCovered();
}
