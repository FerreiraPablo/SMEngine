using Engine.Actors.Components;
using Engine.Shared;

namespace Engine.Core;

/// <summary>
/// A countdown over play. Once begun it shows in the middle of the screen, starts to count, slides to where it settles
/// and counts down to nothing; with none left, time is up. It does not know which room the player is in or why it was
/// begun. Only an update the player plays in their own hands is one of the countdown's: in another's hands
/// (<see cref="Engine.Actors.PlayerState.InAnothersHands"/>) it neither waits, moves nor counts, so it cannot run out
/// while they are held. A game's countdown is built on it, and says what time running out does.
/// </summary>
/// <param name="run">How it runs.</param>
public class PlayCountdown(CountdownRun run) : ISessionService
{
    /// <summary>How far the countdown has come; none until it is first asked, while none has been begun.</summary>
    private StateMachine<PlayCountdown>? _stage;

    /// <summary>How far the countdown has come.</summary>
    private StateMachine<PlayCountdown> Stage => _stage ??= new StateMachine<PlayCountdown>(this, new Inactive());

    /// <summary>The game's count of updates on the update being played, by which the run's cadence says how much it takes.</summary>
    private long _updates;

    /// <summary>What the countdown is held at on the update being played; null for not held.</summary>
    private int? _held;

    /// <summary>Where its readout is on the screen, parts of a pixel and all.</summary>
    private PixelPosition _place;

    /// <summary>Whether the last update was one of the countdown's: one the player played in their own hands.</summary>
    private bool _played;

    /// <summary>How it runs.</summary>
    public CountdownRun Run => run;

    /// <summary>Whether the countdown is running or has run out. One begun is not running until it starts.</summary>
    public bool IsRunning => Stage.Current is not (Inactive or Starting or Stopped);

    /// <summary>
    /// Whether its readout shows: while it runs, on the updates it plays. It does not play, or show, while the player
    /// is in another's hands, unless whoever has them says it shows as it stands (<see cref="ShowsWhileHeld"/>).
    /// </summary>
    public bool IsShown => IsRunning && (_played || ShowsWhileHeld);

    /// <summary>Whether the readout shows as it stands while the player is in another's hands; whoever takes them so says.</summary>
    public bool ShowsWhileHeld { get; set; }

    /// <summary>Whether time is up.</summary>
    public bool IsExpired => Stage.Current is Expired;

    /// <summary>How much time is left, in hundredths of a second.</summary>
    public int Remaining { get; private set; }

    /// <summary>The minutes left.</summary>
    public int Minutes => Remaining / 6000;

    /// <summary>The seconds left within the minute.</summary>
    public int Seconds => Remaining / 100 % 60;

    /// <summary>The hundredths left within the second.</summary>
    public int Hundredths => Remaining % 100;

    /// <summary>Where its readout is on the screen, in pixels.</summary>
    public (int X, int Y) ScreenPlace => (_place.X.Whole, _place.Y.Whole);

    /// <summary>
    /// Begins the countdown from <paramref name="hundredths"/> of a second. It starts on the next update of its own,
    /// which may be this one, and its first wait is counted from the update after.
    /// </summary>
    /// <param name="hundredths">The time given, in hundredths of a second, at least 1.</param>
    public void Begin(int hundredths)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(hundredths);
        Remaining = hundredths;
        (_played, ShowsWhileHeld) = (false, false);
        _place = PixelPosition.FromWhole(run.Centre.X, run.Centre.Y);
        Stage.ChangeTo(new Starting());
        OnBegun();
    }

    /// <summary>Called as the countdown is begun, for what a game's begins with it.</summary>
    protected virtual void OnBegun()
    {
    }

    /// <summary>Stops the countdown where it stands.</summary>
    public void Stop()
    {
        Stage.ChangeTo(new Stopped());
        OnStopped();
    }

    /// <summary>Called as the countdown is stopped.</summary>
    protected virtual void OnStopped()
    {
    }

    /// <summary>Called as time runs out, on the update that takes the last of it.</summary>
    protected virtual void OnExpired()
    {
    }

    /// <summary>What the countdown is held at on this update, where something of the game's keeps it from running out: no less is left than this. Null for nothing.</summary>
    /// <param name="session">The game being played.</param>
    protected virtual int? HeldAt(GameSession session) => null;

    /// <inheritdoc/>
    public virtual void BeginAgain()
    {
        Stage.ChangeTo(new Inactive());
        (_played, ShowsWhileHeld) = (false, false);
        Remaining = 0;
    }

    /// <inheritdoc/>
    public virtual void Step(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _played = !session.Player.State.InAnothersHands;
        if (!_played)
            return;
        (_updates, _held) = (session.Clock.Updates, HeldAt(session));
        Stage.Step();
    }

    /// <summary>None has been begun.</summary>
    private sealed class Inactive : State<PlayCountdown>
    {
        /// <inheritdoc/>
        public override State<PlayCountdown> Step(PlayCountdown owner) => this;
    }

    /// <summary>It has been begun, and starts on its next update, which takes no step of its first wait.</summary>
    private sealed class Starting : State<PlayCountdown>
    {
        /// <inheritdoc/>
        public override State<PlayCountdown> Step(PlayCountdown owner) => new InitialDelay(owner.Run.InitialDelay);
    }

    /// <summary>It shows in the middle of the screen, and does not count yet, even on the update that ends the wait.</summary>
    /// <param name="updates">The updates of the wait.</param>
    private sealed class InitialDelay(int updates) : State<PlayCountdown>
    {
        private int _wait = updates;

        /// <inheritdoc/>
        public override State<PlayCountdown> Step(PlayCountdown owner) => --_wait <= 0 ? new CountingAtCentre(owner.Run.CentreCounting) : this;
    }

    /// <summary>It counts, still in the middle of the screen.</summary>
    /// <param name="updates">The updates it stays there.</param>
    private sealed class CountingAtCentre(int updates) : State<PlayCountdown>
    {
        private int _wait = updates;

        /// <inheritdoc/>
        public override State<PlayCountdown> Step(PlayCountdown owner)
        {
            State<PlayCountdown> next = --_wait <= 0 ? new MovingIntoPlace() : this;
            return owner.Count() ? owner.Stage.Current : next;
        }
    }

    /// <summary>It counts, and slides to where it settles.</summary>
    private sealed class MovingIntoPlace : State<PlayCountdown>
    {
        /// <inheritdoc/>
        public override State<PlayCountdown> Step(PlayCountdown owner)
        {
            CountdownRun run = owner.Run;
            Pixels across = owner._place.X + run.RightwardSpeed, down = owner._place.Y - run.UpwardSpeed;
            bool thereAcross = across.Whole >= run.Settled.X, thereDown = down.Whole < run.Settled.Y;
            owner._place = new PixelPosition(thereAcross ? Pixels.FromWhole(run.Settled.X) : across, thereDown ? Pixels.FromWhole(run.Settled.Y) : down);
            State<PlayCountdown> next = thereAcross && thereDown ? new InPlace() : this;
            return owner.Count() ? owner.Stage.Current : next;
        }
    }

    /// <summary>It counts, where it settled.</summary>
    private sealed class InPlace : State<PlayCountdown>
    {
        /// <inheritdoc/>
        public override State<PlayCountdown> Step(PlayCountdown owner) => owner.Count() ? owner.Stage.Current : this;
    }

    /// <summary>It has run out.</summary>
    private sealed class Expired : State<PlayCountdown>
    {
        /// <inheritdoc/>
        public override State<PlayCountdown> Step(PlayCountdown owner) => this;
    }

    /// <summary>It was stopped.</summary>
    private sealed class Stopped : State<PlayCountdown>
    {
        /// <inheritdoc/>
        public override State<PlayCountdown> Step(PlayCountdown owner) => this;
    }

    /// <inheritdoc/>
    public virtual bool WantsToTakeOver => false;

    /// <inheritdoc/>
    public virtual GameMode? TakesOver(PlayingMode playing) => null;

    /// <summary>
    /// Takes one update's time off what is left, and has time be up when none is; while it is held, no less is left than
    /// it is held at. Returns whether time ran out, the countdown then being in whatever stage running out left it.
    /// </summary>
    /// <returns>True where this update took the last of the time.</returns>
    private bool Count()
    {
        Remaining = Math.Max(0, Remaining - run.Cadence[(int)(_updates % run.Cadence.Count)]);
        if (_held is { } least && Remaining < least)
            Remaining = least;
        if (Remaining != 0)
            return false;
        Stage.ChangeTo(new Expired());
        OnExpired();
        return true;
    }
}
