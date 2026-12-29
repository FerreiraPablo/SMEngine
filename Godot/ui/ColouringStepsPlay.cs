namespace Engine.Ui;

/// <summary>
/// Colourings shown in turn being played by something that holds each for its own updates. It shows nothing until its
/// first step, which shows the first colouring.
/// </summary>
/// <param name="steps">The steps played.</param>
public sealed class ColouringStepsPlay(ColouringSteps steps)
{
    /// <summary>The step it moves to next.</summary>
    private int _next;

    /// <summary>How many more updates what it shows now holds; its first step moves on at once.</summary>
    private int _left = 1;

    /// <summary>Whether steps that end have passed their last colouring.</summary>
    public bool HasEnded { get; private set; }

    /// <summary>The colouring it last moved to, which it goes on showing while that holds and once it has ended; null before its first step.</summary>
    public string? Shown { get; private set; }

    /// <summary>Whether steps that end pass their last colouring on its next step.</summary>
    public bool EndsOnNextStep => !HasEnded && _left == 1 && _next >= steps.Steps.Count && steps.LoopsFrom is null;

    /// <summary>
    /// Plays one update: counts the colouring shown down and, once that has run out, moves to the next, which is
    /// returned, the same colouring again included. Null while a colouring holds, and on the step that steps that end
    /// pass their last and from then on.
    /// </summary>
    public string? Step()
    {
        if (HasEnded || --_left > 0)
            return null;
        if (_next >= steps.Steps.Count)
        {
            if (steps.LoopsFrom is not { } from)
            {
                HasEnded = true;
                return null;
            }

            _next = from;
        }

        ColouringStep step = steps.Steps[_next++];
        _left = step.Updates;
        Shown = step.Colouring;
        return step.Colouring;
    }

    /// <summary>Plays an update of steps that are gone through once: the colouring they show, and nothing once they have shown their last, when they are let go.</summary>
    /// <param name="played">The steps as they play; left null once they have ended.</param>
    /// <returns>The colouring shown; null where none plays.</returns>
    public static string? PlayOut(ref ColouringStepsPlay? played)
    {
        if (played is not { } play)
            return null;
        play.Step();
        if (!play.HasEnded)
            return play.Shown;
        played = null;
        return null;
    }
}
