namespace Engine.Core;

/// <summary>
/// One step of a <see cref="Sequence"/>: something that goes on for some updates and says when it is over. It is
/// played once an update while it is the sequence's step.
/// </summary>
public abstract class SequenceStep
{
    /// <summary>Called once, on the update the step becomes the sequence's, before it is first played.</summary>
    public virtual void Begin()
    {
    }

    /// <summary>Plays one update of the step and says how it stands after it.</summary>
    public abstract StepState Play();
}
