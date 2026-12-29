namespace Engine.Core;

/// <summary>How a <see cref="SequenceStep"/> stands after an update of it is played.</summary>
public enum StepState
{
    /// <summary>It took the update and goes on.</summary>
    Going,

    /// <summary>It took the update and is over: the step after it begins on the next update.</summary>
    Over,

    /// <summary>It is over and took none of the update: the step after it begins on this same update.</summary>
    Passed,
}
