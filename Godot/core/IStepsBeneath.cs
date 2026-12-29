namespace Engine.Core;

/// <summary>A mode with something that goes on beneath a mode laid over it, on an update that mode says so.</summary>
public interface IStepsBeneath
{
    /// <summary>Plays what of this mode goes on beneath the mode laid over it.</summary>
    void StepBeneath();
}
