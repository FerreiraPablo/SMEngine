using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Engine.Actors;

public abstract partial class Enemy
{
    /// <summary>Its timelines, by name.</summary>
    public virtual TimelineSet Timelines { get; private set; } = TimelineSet.None;

    /// <summary>The name of the timeline it is showing; empty for none.</summary>
    public virtual string Playing { get; private set; } = "";

    /// <summary>Whether its timeline is held where it is rather than moving on each update. An enemy sets this for as long as something keeps it from acting.</summary>
    protected virtual bool HoldsTimeline { get; set; }

    /// <summary>
    /// Ends the step of its timeline it is on, whatever time the step had left (<see cref="TimelinePlayer.EndStep"/>):
    /// what it shows stays, and its timeline's next update is the first of what follows.
    /// </summary>
    protected virtual void EndTimelineStep() => _animation?.EndStep();

    /// <summary>Whether the timeline it is showing, one that does not loop, has played through.</summary>
    public virtual bool AnimationIsOver => _animation is { IsOver: true };

    /// <summary>Shows the timeline named <paramref name="name"/> from its start. Naming the one showing changes nothing unless <paramref name="restart"/> is asked for.</summary>
    /// <param name="name">The timeline, by its name among the definition's <c>timelines</c>.</param>
    /// <param name="restart">Whether it begins again where it is the one showing already; it goes on when not given.</param>
    protected virtual void Play(string name, bool restart = false)
    {
        if (name == Playing && !restart && _animation is not null)
            return;
        Playing = name;
        if (_restTimeline.Length == 0)
            _restTimeline = name;
        _animation = new TimelinePlayer(Timelines.Get(name));
        ShowStep(_animation.Shown);
    }

    /// <summary>
    /// Shows the timeline named <paramref name="name"/> from its start once the step showing has had its time: the
    /// picture showing stays out its updates, none of the cues left of the timeline it leaves come, and the new
    /// timeline's first cues come as its first step begins. It is the timeline playing from now.
    /// </summary>
    /// <exception cref="InvalidOperationException">It shows no timeline for another to follow.</exception>
    /// <param name="name">The timeline, by its name among the definition's <c>timelines</c>.</param>
    protected virtual void PlayAfterStep(string name)
    {
        TimelinePlayer playing = _animation ?? throw new InvalidOperationException($"The enemy \"{Name}\" shows no timeline for \"{name}\" to follow.");
        Playing = name;
        playing.FollowWith(Timelines.Get(name));
    }

    /// <summary>
    /// Shows the timeline named <paramref name="name"/> from its start once the picture showing has been held
    /// <paramref name="updates"/> more updates, whatever time its step had left: none of the cues left of the
    /// timeline it leaves come. It is the timeline playing from now.
    /// </summary>
    /// <exception cref="InvalidOperationException">It shows no timeline for another to follow.</exception>
    /// <param name="name">The timeline, by its name among the definition's <c>timelines</c>.</param>
    /// <param name="updates">How many more updates the picture showing is held, at least 1.</param>
    protected virtual void PlayAfterHolding(string name, int updates)
    {
        TimelinePlayer playing = _animation ?? throw new InvalidOperationException($"The enemy \"{Name}\" shows no timeline for \"{name}\" to follow.");
        Playing = name;
        playing.FollowAfterHolding(Timelines.Get(name), updates);
    }

    /// <summary>
    /// The place its timeline has reached, to pick it up from again later. Asked while a cue is being acted on, that is
    /// just past that cue, with the rest of the step still to come; asked at any other time, it is the start of the
    /// step that follows the one showing.
    /// </summary>
    /// <returns>The place, to be given back to resume the timeline from.</returns>
    /// <exception cref="InvalidOperationException">It shows no timeline, or the one it shows has ended.</exception>
    protected virtual TimelineMark MarkTimeline()
    {
        TimelinePlayer playing = _animation ?? throw new InvalidOperationException($"The enemy \"{Name}\" shows no timeline to mark a place in.");
        if (_cueBeingActedOn >= 0)
            return new TimelineMark(Playing, _cueStep, _cueBeingActedOn + 1);
        if (playing.IsOver)
            throw new InvalidOperationException($"The timeline \"{Playing}\" of the enemy \"{Name}\" has ended and has no place to mark.");
        if (playing.IsAtStepStart || playing.IsFollowed)
            return new TimelineMark(Playing, playing.IsFollowed ? 0 : playing.StepIndex, 0);
        int next = playing.StepIndex + 1 < playing.Timeline.Steps.Count
            ? playing.StepIndex + 1
            : playing.Timeline.LoopsTo ?? throw new InvalidOperationException($"The timeline \"{Playing}\" of the enemy \"{Name}\" ends after the step showing.");
        return new TimelineMark(Playing, next, 0);
    }

    /// <summary>Picks its timeline up again from a place marked earlier.</summary>
    /// <param name="mark">The place, as <see cref="MarkTimeline"/> gave it.</param>
    protected virtual void ResumeTimeline(TimelineMark mark)
    {
        Playing = mark.Name;
        _animation = TimelinePlayer.Resuming(Timelines.Get(mark.Name), mark.Step, mark.CuesPassed);
        ShowStep(_animation.Shown);
    }

    /// <summary>
    /// The picture shown for a step of its timeline. The engine's enemy shows the step's own; an enemy whose pictures
    /// depend on something more, such as what state its body is in, says which here.
    /// </summary>
    /// <param name="step">The step about to be shown.</param>
    /// <returns>The picture's file; empty to show nothing.</returns>
    protected virtual string PictureOf(TimelineStep step) => step.Picture;

    /// <summary>
    /// Shows a step of its timeline on its own visual: the picture it shows for the step, where the step puts its
    /// picture. A timeline that places its own pictures is shown where it places them.
    /// </summary>
    /// <param name="step">The step to show, of its own timeline or of the copy played for the look alone.</param>
    protected virtual void ShowStep(TimelineStep step)
    {
        // A step shown as another picture than its own is shown as that picture, not as the pieces the step has.
        string shown = PictureOf(step);
        Visual?.Show(shown == step.Picture ? step : step with { Picture = shown, Pieces = null });
    }

    /// <summary>
    /// Called for each cue the enemy's timeline reaches that is the enemy's own. The base acts on three itself:
    /// "sound:" and a sound's name asks for that sound, "always_active" makes the enemy go on behaving however far
    /// from the view it is, and "not_always_active" ends that. For an enemy whose colliders have poses
    /// (<see cref="PoseColliders"/>) it acts on a fourth: "pose:" and a pose's name puts them in that pose. And two let
    /// a timeline react: "branch:" with a condition and a timeline goes to that timeline where the condition holds, and
    /// "interrupt:" with the same breaks off for it and comes back (<see cref="ConditionHolds"/>, <see cref="Interrupt"/>).
    /// </summary>
    /// <param name="cue">The cue, as the timeline's step writes it.</param>
    protected virtual void OnCue(string cue)
    {
        if (!TakesAnyCue)
            throw Cue.Unknown(cue, $"The enemy \"{Name}\"");
    }

    /// <summary>
    /// Whether a cue it does not act on is no error: so for a kind whose cues are for code the engine cannot read, as
    /// a mod's enemy's are. For every other kind a cue nothing acts on is a mistake in its data, and stops the game.
    /// </summary>
    protected virtual bool TakesAnyCue => this is IModded;

    private const string PoseCue = "pose:", BranchCue = "branch:", InterruptCue = "interrupt:";

    /// <summary>The place in the timeline it broke off for another (<see cref="Interrupt"/>); none while it has broken off none.</summary>
    private TimelineMark? _interrupted;

    /// <summary>The playing of the timeline it broke off for, which gives way when it has played to its end.</summary>
    private TimelinePlayer? _interrupting;

    /// <summary>
    /// Whether a condition one of its timelines names holds now: asked as the timeline reaches a "branch:" or an
    /// "interrupt:" cue, by the condition's name, as a cue is answered by its name. The timeline's data says what is
    /// shown and asked; the enemy's code says what is so. The engine's enemy knows no condition: one it is asked is an error.
    /// </summary>
    /// <param name="condition">The condition's name, as the timeline's cue has it.</param>
    /// <returns>True where it holds now.</returns>
    /// <exception cref="InvalidOperationException">The enemy does not know the condition.</exception>
    protected virtual bool ConditionHolds(string condition) =>
        throw new InvalidOperationException($"The timeline \"{Playing}\" of the enemy \"{Name}\" asks whether \"{condition}\" holds, which the enemy does not know.");

    /// <summary>
    /// Breaks its timeline off for <paramref name="timeline"/> and comes back: the place it has reached is kept
    /// (<see cref="MarkTimeline"/>), the other plays from its start, and when that has played to its end the first goes on
    /// from the place kept. Something else played meanwhile leaves the place kept, to be come back to by
    /// <see cref="ResumeInterrupted"/>. Breaking off again before coming back keeps only the later place.
    /// </summary>
    /// <param name="timeline">The name of the timeline to play in between.</param>
    protected virtual void Interrupt(string timeline)
    {
        _interrupted = MarkTimeline();
        Play(timeline, restart: true);
        _interrupting = _animation;
    }

    /// <summary>Whether it has broken a timeline off that it has yet to come back to.</summary>
    protected virtual bool HasInterrupted => _interrupted is not null;

    /// <summary>Goes on with the timeline it broke off, from the place kept.</summary>
    /// <exception cref="InvalidOperationException">It has broken none off.</exception>
    protected virtual void ResumeInterrupted()
    {
        TimelineMark mark = _interrupted ?? throw new InvalidOperationException($"The enemy \"{Name}\" has broken off no timeline to go on with.");
        (_interrupted, _interrupting) = (null, null);
        ResumeTimeline(mark);
    }

    /// <summary>
    /// Called in each of its turns once its timeline has moved on, or would have: what of the enemy goes by where its
    /// timeline has left it takes its place here, as a part that is an enemy of its own and follows this one, taking
    /// its turn after this one's.
    /// </summary>
    protected virtual void AfterTimeline()
    {
    }

    /// <summary>
    /// Moves its timeline on by one update, acts on the cues reached, going straight on into a timeline a cue starts,
    /// and shows the picture of the step the update fell in. Nothing while its timeline is held.
    /// </summary>
    protected virtual void StepAnimation()
    {
        // A timeline that broke another off and has played to its end gives way to the one it broke off.
        if (_interrupted is not null && _animation is { IsOver: true } && ReferenceEquals(_animation, _interrupting))
            ResumeInterrupted();
        if (_animation is null || HoldsTimeline)
            return;
        // A cue may start another timeline. The rest of the old step's cues are then dropped, and the new timeline's
        // first step begins in this same update, so that nothing is lost between the two.
        for (int switches = 0; ; switches++)
        {
            if (switches > MostTimelineSwitches)
                throw new InvalidOperationException($"The timelines of the enemy \"{Name}\" start one another without end; the last was \"{Playing}\".");
            TimelinePlayer playing = _animation;
            FrameTimeline stepped = playing.Timeline;
            _cueStep = playing.StepIndex;
            IReadOnlyList<string> cues = playing.Step();
            for (int index = 0; index < cues.Count && _animation == playing; index++)
            {
                string cue = cues[index];
                _cueBeingActedOn = stepped.Steps[_cueStep].Cues.Count - cues.Count + index;
                // Three cues mean the same for every enemy; the rest are the enemy's own.
                if (cue.StartsWith("sound:", StringComparison.Ordinal))
                    Sound(cue["sound:".Length..]);
                else if (cue == "always_active")
                    AlwaysActive = true;
                else if (cue == "not_always_active")
                    AlwaysActive = false;
                else
                {
                    // An enemy whose colliders have poses takes the one a "pose:" cue names; a timeline may go to
                    // another, or break off for one, where a condition the enemy answers holds; any other cue is its own.
                    if (PoseColliders is { } poses && cue.StartsWith(PoseCue, StringComparison.Ordinal))
                    {
                        string pose = cue[PoseCue.Length..];
                        poses.Take(pose);
                        OnPoseTaken(pose);
                    }
                    else if (cue.StartsWith(BranchCue, StringComparison.Ordinal))
                    {
                        (string condition, string timeline) = ConditionAndTimeline(cue, BranchCue);
                        if (ConditionHolds(condition))
                            Play(timeline, restart: true);
                    }
                    else if (cue.StartsWith(InterruptCue, StringComparison.Ordinal))
                    {
                        (string condition, string timeline) = ConditionAndTimeline(cue, InterruptCue);
                        if (ConditionHolds(condition))
                            Interrupt(timeline);
                    }
                    else
                        OnCue(cue);
                    if (Room.AnswersMoments)
                        Room.Happens(RoomMoments.CueReached, cue, Name);
                }
                _cueBeingActedOn = -1;
                if (IsDead)
                    return;
            }

            if (_animation == playing)
                break;
        }

        // The picture is that of the step this update fell in: it changes on the update the step's cues come.
        ShowStep(_animation.Shown);
    }

    /// <summary>How many times in one update its timelines may start one another before that is taken for a mistake in them.</summary>
    private const int MostTimelineSwitches = 64;

    /// <summary>The step whose cues are being acted on, and which of them; the latter is below nothing when none is.</summary>
    private int _cueStep;

    /// <summary>Which of the cues of <see cref="_cueStep"/> is being acted on, counted from 0; -1 when none is.</summary>
    private int _cueBeingActedOn = -1;
}
