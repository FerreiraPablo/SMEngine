namespace Engine.Ui;

/// <summary>
/// Named colourings shown in turn, as a glow is (<see cref="Colourings"/>), and the step gone back to after the last
/// where they go round. Where <see cref="ColourSteps"/> plays changes of colours on what it is shown on by its own
/// count, this is only the list: what glows keeps its own place in it, or plays it (<see cref="ColouringStepsPlay"/>),
/// and lays the colouring named on a layer of its own (<see cref="ColourLayers"/>).
/// </summary>
/// <param name="Steps">The steps, in order.</param>
/// <param name="LoopsFrom">The step gone back to after the last; null for steps that end there.</param>
public record ColouringSteps(IReadOnlyList<ColouringStep> Steps, int? LoopsFrom)
{
    /// <summary>The steps given, found usable.</summary>
    /// <exception cref="InvalidDataException">There is no step, one shows for no updates, or they go back to a step there is not.</exception>
    /// <param name="steps">The steps, in order.</param>
    /// <param name="loopsFrom">The step gone back to after the last; null for steps that end there.</param>
    /// <param name="what">What they are the steps of, for an error.</param>
    public static ColouringSteps Of(IReadOnlyList<ColouringStep> steps, int? loopsFrom, string what)
    {
        ArgumentNullException.ThrowIfNull(steps);
        if (steps.Count == 0 || steps.Any(step => step.Updates < 1))
            throw new InvalidDataException($"{what} has no step, or a step that shows for no updates.");
        if (loopsFrom is < 0 || loopsFrom >= steps.Count)
            throw new InvalidDataException($"{what} goes back to its step {loopsFrom}, which it does not have.");
        return new ColouringSteps(steps, loopsFrom);
    }

    /// <summary>The step <paramref name="place"/> reads, for something that keeps the place and the step's updates itself: past the last step, the last.</summary>
    /// <param name="place">The place, from 0 for the first step; it may be past the last.</param>
    public virtual ColouringStep At(int place) => place < Steps.Count ? Steps[place] : Steps[^1];

    /// <summary>
    /// The place after <paramref name="place"/> for something that keeps it itself: the next step, and after the last,
    /// or after a place past it, the step gone back to, or for steps that end the last, where it rests.
    /// </summary>
    /// <param name="place">The place left, from 0 for the first step; it may be past the last.</param>
    public int After(int place) => place + 1 < Steps.Count ? place + 1 : LoopsFrom ?? Steps.Count - 1;

    /// <summary>
    /// The colouring shown next from <paramref name="place"/> by something that shows one on every update, whatever
    /// the steps' own lengths: the place is moved past it. Null once steps that end have ended. A place kept in one
    /// list goes on in another of as many steps.
    /// </summary>
    /// <param name="place">The step shown next, from 0; left as the one after it, which may be past the last.</param>
    public string? Next(ref int place) => NextStep(ref place)?.Colouring;

    /// <summary>
    /// The step that follows <paramref name="place"/>, which is moved past it: for something that holds each
    /// colouring for its own updates and keeps the place itself. Null once steps that end have ended.
    /// </summary>
    /// <param name="place">The step given, from 0; left as the one after it, which may be past the last.</param>
    public ColouringStep? NextStep(ref int place)
    {
        if (place >= Steps.Count)
        {
            if (LoopsFrom is not { } from)
                return null;
            place = from;
        }

        return Steps[place++];
    }
}
