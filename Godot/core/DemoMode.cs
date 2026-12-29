using Engine.Input;
using Engine.World;

namespace Engine.Core;

/// <summary>
/// A demo: play in a room, with the buttons pressed by a recording. The screen is black for a number of updates while
/// its room is made ready; play is shown for one update and then for as many as the demo lasts, whatever the
/// recording's length; its last picture is held, nothing moving; and the screen is black again, on the last update of
/// which what follows does: the next demo of its set (<see cref="DemoSchedule"/>), or what the game has follow the
/// last. Anything pressed after its first update of play, or while its last picture is held, ends it there. It ends at
/// once when play leads anywhere a demo does not follow (<see cref="StaysTheDemo"/>).
/// </summary>
public abstract partial class DemoMode : PlayingMode, ITakes<DemoSchedule>
{
    /// <summary>Which demo follows which, handed as the demo takes control.</summary>
    private DemoSchedule? _schedule;

    /// <inheritdoc/>
    public void Take(DemoSchedule service) => _schedule = service;

    /// <summary>The buttons the demo presses, one update's at a time; once they run out it presses nothing.</summary>
    private readonly RecordedInputSource _recording;

    /// <summary>The updates of play it lasts after its first, its last picture is held, and the screen is black before and after it.</summary>
    private readonly int _lasts, _holds, _loads, _leaves;

    /// <summary>The part of it the demo is in.</summary>
    private readonly Engine.Actors.Components.StateMachine<DemoMode> _part;

    /// <summary>The buttons pressed on the update being played, which a press among them ends the demo by.</summary>
    private GameInput? _input;

    /// <summary>What the update being played hands over to: the demo itself, unless a part of it says another.</summary>
    private GameMode? _follows;

    /// <summary>The updates of play it has shown.</summary>
    private int _played;

    /// <summary>A demo that plays <paramref name="recording"/> in its room.</summary>
    /// <param name="entry">Where in the room the player starts.</param>
    /// <param name="recording">The room and the buttons pressed.</param>
    /// <param name="lastsUpdates">The updates of play shown after the first.</param>
    /// <param name="loadingUpdates">The updates the screen is black before play: the one its room is made ready on, and the rest after.</param>
    /// <param name="holdUpdates">The updates its last picture is held.</param>
    /// <param name="leavingUpdates">The updates the screen is black after it: those on which what follows is chosen, and the one it follows on.</param>
    protected DemoMode(RoomEntry entry, DemoRecording recording, int lastsUpdates, int loadingUpdates, int holdUpdates, int leavingUpdates)
        : base((recording ?? throw new ArgumentNullException(nameof(recording))).Room, entry)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(loadingUpdates);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(holdUpdates);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(leavingUpdates);
        _recording = new RecordedInputSource(recording);
        (_lasts, _loads, _holds, _leaves) = (lastsUpdates, loadingUpdates, holdUpdates, leavingUpdates);
        _part = new Engine.Actors.Components.StateMachine<DemoMode>(this, new Loading(loadingUpdates));
    }

    /// <inheritdoc/>
    /// <remarks>A demo is played by its recording: no controls are shown over it.</remarks>
    protected override bool PlayerPlays => false;

    /// <summary>On the first of its black updates: the player is given what the demo gives them and its room is set up.</summary>
    protected abstract void SetUp();

    /// <summary>Whether the demo goes on where its play hands over to <paramref name="next"/>, as through a door to the next room; anywhere else ends it.</summary>
    /// <param name="next">What an update of its play handed over to, other than itself.</param>
    protected virtual bool StaysTheDemo(GameMode next) => false;

    /// <summary>The control scheme whose inputs its recording holds, which answers and settles them: the game's first, unless the game says it is another's.</summary>
    protected virtual Engine.Input.ControlScheme RecordedIn => Session.Definition.FirstScheme(Session);

    /// <summary>Whether it is one of a set, the next of which follows it (<see cref="DemoSchedule"/>); a demo shown on its own is not.</summary>
    protected virtual bool IsOfASet => true;

    /// <summary>Whether it is on screen: past what it is black for as it begins, and before it is as it ends.</summary>
    public bool Shows => _part.Current is Playing or Holding && _played > 1;

    /// <summary>Whether its last picture is held, for no more than <paramref name="updates"/> more.</summary>
    /// <param name="updates">The updates left, at most, before it goes from the screen.</param>
    public bool IsLeftFor(int updates) => _part.Current is Holding held && held.Left <= updates;

    /// <summary>Ends it here, as if it had played out.</summary>
    protected void EndHere() => Leave(cancelled: false);

    /// <summary>What follows the demo.</summary>
    /// <param name="cutShort">Whether a press, or play that led elsewhere, ended it, and not its own end.</param>
    /// <param name="next">Played out, the demo that follows it in its set; null after the last of a set, and when it was cut short.</param>
    protected abstract GameMode Over(bool cutShort, string? next);

    /// <inheritdoc/>
    protected override void Enter()
    {
        base.Enter();
        if (ReadiesFirstRoom)
            _part.ChangeTo(new Readying());

        // The screen is black until its first update of play.
        Session.Darkness.Show(Session.Darkness.Levels);
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        (_input, _follows) = (input, this);
        _part.Step();
        return _follows;
    }

    /// <summary>Plays an update of the demo's play, pressed by its recording. Returns what it hands over to.</summary>
    private GameMode PlayUpdate() => base.Step(Session.Schemes.IntentsOfRecorded(_recording.Next(), RecordedIn));

    /// <summary>Whether anything was pressed on the update being played, the pointer too.</summary>
    private bool WasPressed => _input!.AnyPressed || _input.Pointer.Pressed;

    /// <summary>The screen is black while its first room is made ready a step an update, for a demo that has it so (<see cref="PlayingMode.ReadiesFirstRoom"/>).</summary>
    private sealed class Readying : Engine.Actors.Components.State<DemoMode>
    {
        /// <inheritdoc/>
        public override Engine.Actors.Components.State<DemoMode> Step(DemoMode owner)
        {
            owner.PrepareMore();
            if (owner.HasMoreToPrepare)
                return this;
            owner.EnterFirstRoom();
            return new Loading(owner._loads);
        }
    }

    /// <summary>The screen is black while its room is made ready: it is set up on the first of these updates.</summary>
    /// <param name="updates">The updates the screen is black for.</param>
    private sealed class Loading(int updates) : Engine.Actors.Components.State<DemoMode>
    {
        private int _left = updates;

        /// <inheritdoc/>
        public override Engine.Actors.Components.State<DemoMode> Step(DemoMode owner)
        {
            if (_left == owner._loads)
                owner.SetUp();
            return --_left == 0 ? new Playing() : this;
        }
    }

    /// <summary>Play is shown, pressed by the recording.</summary>
    private sealed class Playing : Engine.Actors.Components.State<DemoMode>
    {
        /// <inheritdoc/>
        public override Engine.Actors.Components.State<DemoMode> Step(DemoMode owner)
        {
            if (owner._played == 0)
                owner.Session.Darkness.Show(0);
            owner._played++;
            GameMode next = owner.PlayUpdate();
            // Nothing a demo leads to is followed but what the game says is still the demo.
            if (!ReferenceEquals(next, owner) && !owner.StaysTheDemo(next))
            {
                owner._follows = owner.Over(cutShort: true, next: null);
                return owner._part.Current;
            }

            // Its first update of play listens for nothing; on the others anything pressed ends it, the pointer too.
            if (owner._played > 1 && owner.WasPressed)
            {
                owner.Leave(cancelled: true);
                return owner._part.Current;
            }

            // It plays one update and then for as long as it lasts; a recording that ends sooner presses nothing more.
            owner._follows = next;
            return owner._played > owner._lasts ? new Holding(owner._holds) : owner._part.Current;
        }
    }

    /// <summary>Its last picture is held, nothing of the room taking a turn.</summary>
    /// <param name="updates">The updates it is held.</param>
    private sealed class Holding(int updates) : Engine.Actors.Components.State<DemoMode>
    {
        /// <summary>The updates left of it.</summary>
        public int Left { get; private set; } = updates;

        /// <inheritdoc/>
        public override Engine.Actors.Components.State<DemoMode> Step(DemoMode owner)
        {
            if (owner.WasPressed)
                owner.Leave(cancelled: true);
            else if (--Left == 0)
                owner.Leave(cancelled: false);
            return owner._part.Current;
        }
    }

    /// <summary>The screen is black again: until the last black update what follows is chosen; on the last it follows.</summary>
    /// <param name="updates">The updates the screen is black for.</param>
    /// <param name="cancelled">Whether a press ended the demo, after which the next of its set does not follow.</param>
    private sealed class Leaving(int updates, bool cancelled) : Engine.Actors.Components.State<DemoMode>
    {
        private int _left = updates;

        /// <summary>The demo that follows it in its set, chosen on its black updates; null after the last of a set.</summary>
        private string? _next;

        /// <inheritdoc/>
        public override Engine.Actors.Components.State<DemoMode> Step(DemoMode owner)
        {
            if (--_left > 0)
            {
                if (!cancelled && owner.IsOfASet)
                    _next = owner._schedule!.AfterDemo();
                return this;
            }

            owner._follows = cancelled ? owner.Over(cutShort: true, next: null) : owner.Over(cutShort: false, _next);
            return this;
        }
    }

    /// <summary>Ends what the demo shows: the screen is black from this update, for the updates the demo takes to leave.</summary>
    /// <param name="cancelled">Whether a press ended it, after which the next demo of its set does not follow.</param>
    private void Leave(bool cancelled)
    {
        _part.ChangeTo(new Leaving(_leaves, cancelled));
        Session.Darkness.Show(Session.Darkness.Levels);
    }
}
