using Engine.Actors;
using Engine.Ui;
using Engine.Input;
using Engine.Shared;
using Engine.World;

namespace Engine.Core;

/// <summary>
/// Play itself: the mode in which a room is played. It owns the room being played, steps it each update, and hands
/// over to whatever play calls for: a room transition when the player enters an exit, a message, the pause screen, or
/// the mode that follows the player's death. A game says what is stopped while the rest runs by overriding
/// <see cref="WhatIsStopped"/>.
/// </summary>
public partial class PlayingMode : GameMode, IRoomPlay
{
    /// <summary>The file of the room play starts in, by its path in the assets tree.</summary>
    private readonly string _firstRoom;

    /// <summary>The name of the entry point play starts at there.</summary>
    private readonly string _firstEntryPoint;

    /// <summary>How the player arrives there; null to stand at the entry point, still and facing right.</summary>
    private readonly RoomEntry? _firstEntry;

    /// <summary>The room being played; null until the mode takes control.</summary>
    private Room? _room;

    /// <summary>The file of the room being played, by its path in the assets tree; empty until the mode takes control.</summary>
    private string _roomScene = "";

    /// <summary>
    /// The room made ready ahead of its entering (<see cref="PrepareRoom"/>), by its scene: a child of the mode, hidden and
    /// still, until it is entered or another is made ready; none while none is.
    /// </summary>
    private (string Scene, Room Room)? _prepared;

    /// <summary>Play starting in <paramref name="room"/> at <paramref name="entryPoint"/>, as a new game begins or after loading a save.</summary>
    /// <param name="room">The room's file, by its path in the assets tree.</param>
    /// <param name="entryPoint">The entry point's name.</param>
    public PlayingMode(string room, string entryPoint)
    {
        _firstRoom = room;
        _firstEntryPoint = entryPoint;
    }

    /// <summary>Play starting in <paramref name="room"/> with the player arriving as <paramref name="entry"/> says.</summary>
    /// <param name="room">The room's file, by its path in the assets tree.</param>
    /// <param name="entry">Where they arrive, how they are moving and which way they face.</param>
    public PlayingMode(string room, RoomEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        _firstRoom = room;
        _firstEntryPoint = entry.EntryPoint;
        _firstEntry = entry;
    }

    /// <summary>What is shown over play; null until the mode takes control, and for a game that shows nothing.</summary>
    private GameHud? _hud;

    /// <summary>Dynamic same-room split-screen overlay when co-op camera is set to SplitScreen; sits beneath the HUD.</summary>
    private CoopSplitView? _splitView;

    /// <summary>The notice shown over play, where one is (<see cref="GameSession.RequestNotice"/>).</summary>
    private readonly MessageNotice _notice = new() { Name = "Notice" };

    /// <summary>What is shown over play, if the game shows anything.</summary>
    public GameHud? Hud => _hud;

    /// <summary>The room being played.</summary>
    public Room Room => _room ?? throw new InvalidOperationException("Play has no room yet.");

    /// <summary>
    /// Whether the player plays this play, and so is shown the controls on the screen (#4835): a demo, which a recording
    /// plays, says not.
    /// </summary>
    protected virtual bool PlayerPlays => true;

    /// <inheritdoc/>
    protected override void Enter()
    {
        AddChild(_notice);
        _hud = Session.Definition.CreateHud();
        _splitView = new CoopSplitView { Layer = (_hud?.Layer ?? 10) - 1 };
        AddChild(_splitView);
        if (_hud is not null)
        {
            _hud.ShowsControls = PlayerPlays;
            AddChild(_hud);
            _hud.Present(Session);
        }

        ChangeRoom(_firstRoom, _firstEntry ?? new RoomEntry(_firstEntryPoint, PixelVelocity.Zero, Facing.Right));
    }

    /// <summary>
    /// Begins making the room at <paramref name="scene"/>, to be arrived in at <paramref name="entryPoint"/>, ready ahead
    /// of <see cref="ChangeRoom"/> to it, as a door's passage begins (#4938): it is made, and put in the tree hidden and
    /// still, and the rest of its preparation is taken a step an update (<see cref="PrepareMore"/>), so that its tiles are
    /// drawn and lit then, not all on the update the room is entered. Nothing of play changes: the room is set up, and
    /// entered, on the same update as ever, and one whose version comes out other by then loads its terrain again as it
    /// is set up.
    /// </summary>
    /// <param name="scene">The room's file, by its path in the assets tree.</param>
    /// <param name="entryPoint">The name of the entry point it will be arrived in at.</param>
    public void PrepareRoom(string scene, string entryPoint)
    {
        DropPrepared();
        Room room = Session.Definition.CreateRoom(scene, Session.Content);
        room.Visible = false;
        room.ProcessMode = ProcessModeEnum.Disabled;
        AddChild(room);
        _prepared = (scene, room);
        room.BeginPreparing(Session, Session.Player, entryPoint);
    }

    /// <summary>Takes the next step of making the room ready ahead (<see cref="PrepareRoom"/>), if one is being made ready and a step is left.</summary>
    public void PrepareMore() => _prepared?.Room.PrepareNext();

    /// <summary>Lets go of the room made ready, if one is.</summary>
    private void DropPrepared()
    {
        if (_prepared is not { } prepared)
            return;
        _prepared = null;
        RemoveChild(prepared.Room);
        prepared.Room.Free();
    }

    /// <summary>Leaves the room being played, if any, and sets up the room at <paramref name="scene"/> for the player's arrival: the one made ready for it, if one is.</summary>
    /// <param name="scene">The room's file, by its path in the assets tree.</param>
    /// <param name="entry">Where the player arrives there, how they are moving and which way they face.</param>
    public void ChangeRoom(string scene, RoomEntry entry)
    {
        if (_room is not null)
        {
            _room.Teardown();
            RemoveChild(_room);
            _room.Free();
        }

        if (_prepared is { } prepared && prepared.Scene == scene)
        {
            _prepared = null;
            _room = prepared.Room;
            _room.ProcessMode = ProcessModeEnum.Inherit;
            _room.Visible = true;
        }
        else
        {
            DropPrepared();
            _room = Session.Definition.CreateRoom(scene, Session.Content);
            AddChild(_room);
        }

        _roomScene = scene;
        _notice.Close();
        _room.Setup(Session, Session.Player, entry, asksForMusic: true);

        // Every other player of the session comes in behind the first, at the same way in: one of them through a door
        // takes them all with them, and none is left in the room behind. Staggered a little apart, where the way in
        // has room for them.
        PixelPosition arrival = _room.ArrivalPlace(entry);
        foreach (Actors.Player player in Session.Players.Skip(1))
        {
            int slot = Session.PlayerSlot(player);
            int shift = slot switch { 1 => -16, 2 => 16, 3 => -32, _ => 0 };
            _room.AddPlayer(player, arrival + PixelOffset.FromWhole(shift, 0), entry.Facing, entry);
        }

        _hud?.Refresh(Session, _room);
        _splitView?.SetActive(false);

        // What the room left drew is let go of, and so is what its C# objects made and held: those are freed only as
        // the collector reaches them, which on a device that makes little garbage can be never, so they are collected
        // here, as play changes rooms (#4103), in the background, not stopping the update it is asked on (#4938).
        Session.Content.LetGoOfUnusedPictures();
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: false);
    }

    /// <summary>The input of the update that was suspended for a message, which the rest of it is played with.</summary>
    private GameInput _suspendedInput = GameInput.None;

    /// <summary>Whether the update just played handed over to a message.</summary>
    private bool _handedToMessage;

    /// <summary>The first of the messages now covering play: the only one of them that may have cut off the sounds.</summary>
    private MessageBoxMode? _firstMessage;

    /// <summary>
    /// An update that hands over to a message gives the sounds no turn: the message gives that turn on the update
    /// it hands back.
    /// </summary>
    public override ClosingSoundWork SoundWorkAtClose => _handedToMessage ? ClosingSoundWork.None : ClosingSoundWork.Usual;

    /// <summary>The terms the update being played is played on, and its input.</summary>
    private PlayTerms _terms = PlayTerms.Usual;

    /// <summary>What <see cref="UpdateInput"/> says; nothing held before the first update.</summary>
    private GameInput _input = GameInput.None;

    /// <summary>
    /// The input the update being played, or the last one played, is played with: with what the pointer pressed of the
    /// HUD's controls held (<see cref="GameHud.WithControlsHeld"/>), as a pause made for the update reads it.
    /// </summary>
    public GameInput UpdateInput => _input;

    /// <summary>Whether, as the player's energy was settled, the update was already going to take play elsewhere.</summary>
    private bool _leadsElsewhere;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input) => Play(input, PlayTerms.Usual);

    /// <summary>
    /// Plays one whole update of play for a mode laid over it, on <paramref name="terms"/>. Returns the mode play
    /// hands over to, which takes control in place of the mode laid over it, or null when play goes on beneath.
    /// </summary>
    /// <param name="input">What the player wants on this update.</param>
    /// <param name="terms">What of an update of play goes on beneath that mode.</param>
    public GameMode? PlayBeneath(GameInput input, PlayTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        GameMode next = Play(input, terms);
        return ReferenceEquals(next, this) ? null : next;
    }

    /// <summary>Whatever lasts beyond the room and runs beside it plays its update: the session's services.</summary>
    /// <param name="room">The room being played, its view having just followed the player.</param>
    void IRoomPlay.AfterView(Room room)
    {
        foreach (ISessionService service in Session.Services)
            service.Step(Session);
    }

    /// <summary>
    /// A player whose energy is gone does not begin to die on an update that takes play elsewhere: one on which a
    /// service wants control or the pause is asked for, as the room itself holds it off for an exit entered. Play
    /// beneath another mode holds off what its terms say.
    /// </summary>
    /// <param name="room">The room being played, about to settle the player's energy.</param>
    (bool MayDie, bool MayBeSaved) IRoomPlay.EmptyEnergyTerms(Room room)
    {
        _leadsElsewhere = (_terms.ServicesMayTakeOver && Session.Services.Any(service => service.WantsToTakeOver)) || PauseIsAsked();
        return (_terms.PlayerMayDie && !_leadsElsewhere, _terms.PlayerMayBeSaved);
    }

    /// <summary>
    /// Whether this update's input asks for the pause and play may give it: the player's state lets it be asked for
    /// (<see cref="PlayerState.LetsPause"/>), they have entered no exit on this update, which is gone through instead, and the game lets the pause be asked for here.
    /// </summary>
    private bool PauseIsAsked()
    {
        if (!Session.Coop || Session.CoopInputs.Count == 0)
            return _terms.MayPause && _input.WasPressed(GameAction.Pause) && Session.Player.State.LetsPause
                && Room.ExitEntered is null && Session.Definition.PauseMayBeAsked(Session, Room);

        // Any living player's Start asks for the pause, as the first player's does alone: a dead player's Start asks
        // to come back instead, and is answered before play, never here; and a Start that joined or brought a player
        // back on this very update asks for nothing, being spent on that.
        bool asked = false;
        foreach (Actors.Player player in Room.PlayersInRoom)
        {
            if (player.IsDeadWaiting || _startSpentThisUpdate.Contains(player))
                continue;
            int slot = Session.PlayerSlot(player);
            GameInput own = slot >= 0 && slot < Session.CoopInputs.Count ? Session.CoopInputs[slot] : _input;
            if (own.WasPressed(GameAction.Pause) && player.State.LetsPause)
            {
                asked = true;
                break;
            }
        }

        return _terms.MayPause && asked && Room.ExitEntered is null
            && Session.Definition.PauseMayBeAsked(Session, Room);
    }

    /// <summary>
    /// Plays one update of play on the terms given, and returns the mode in control next. The notice is play's own:
    /// whatever takes control from play takes it away, as play beneath stops and it would stay up, still, under what
    /// covers it.
    /// </summary>
    /// <param name="input">What the player wants on this update.</param>
    /// <param name="terms">What of an update of play goes on.</param>
    private GameMode Play(GameInput input, PlayTerms terms)
    {
        return KeepingNotice(PlayUpdate(input, terms));
    }

    /// <summary>Hands on <paramref name="next"/>, taking the notice away where it takes control from play.</summary>
    /// <param name="next">The mode in control next: this one while play goes on.</param>
    private GameMode KeepingNotice(GameMode next)
    {
        if (!ReferenceEquals(next, this))
        {
            _notice.Close();
            _splitView?.SetActive(false);
        }
        return next;
    }

    /// <summary>Plays one update of play on the terms given, and returns the mode in control next.</summary>
    /// <param name="input">What the player wants on this update, before the controls on the screen are added to it.</param>
    /// <param name="terms">What of an update of play goes on.</param>
    private GameMode PlayUpdate(GameInput input, PlayTerms terms)
    {
        _handedToMessage = false;

        // What the controls on the screen hold is held for the whole update (#4627, #4814).
        input = _hud?.WithControlsHeld(input) ?? input;
        (_terms, _input) = (terms, input);

        // The players' states play their part in the update's beginning first: what each gives way to is the state
        // the whole update is played in, the pause and what the update holds still decided by it. Only the room's
        // opening may still wait, where a state that gave way says it does.
        bool opensStill = false;
        foreach (Actors.Player player in Room.PlayersInRoom)
        {
            if (!player.IsDeadWaiting && player.GiveWayAsUpdateBegins())
                opensStill = true;
        }

        // A pause asked for outside an update of play, or one an update could not give, comes before play goes on.
        if (terms.MayPause && Session.TakePauseRequest() is { } askedBy)
            return Session.Definition.CreatePauseMode(this, askedBy);

        // Players joining and coming back from death are put into the room here, before it is played and outside
        // every pass over it: a gamepad pressing Start joined them, and the wait out, in their inputs above.
        ConsumeCoopJoins();
        Room.Step(input, WhatIsStopped(), this, opensStill, Session.CoopInputs.Count > 0 ? Session.CoopInputs : null);

        // A message asked for by the time the room's objects have played is shown at once: the rest of the update,
        // the room's and play's own, is played on the update the message hands back.
        if (Room.UpdateIsSuspended)
        {
            _suspendedInput = input;
            return NextMessage(input, followsAnother: false)
                ?? throw new InvalidOperationException("The room suspended its update for a message, and none is waiting.");
        }

        return AfterRoom(input);
    }

    /// <summary>
    /// A message hands control back. The next message waiting opens as the one before it hands back, and what is
    /// left of the suspended update waits for it too; with none waiting, the player asks again for the sounds the
    /// messages cut off, if they did, and the rest of the suspended update is played now, with the input it began with.
    /// </summary>
    /// <param name="input">The input of the update the message hands back on, against which a next message takes a press as new.</param>
    public override GameMode TakeBack(GameInput input)
    {
        if (NextMessage(input, followsAnother: true) is { } next)
            return next;
        if (_firstMessage is { CutSoundsOff: true })
        {
            foreach (Actors.Player player in Room.PlayersInRoom)
            {
                if (!player.IsDeadWaiting)
                    player.ResumeSoundsAfterSilence();
            }
        }
        _firstMessage = null;
        if (!Room.UpdateIsSuspended)
            return this;
        Room.FinishSuspendedUpdate();
        return KeepingNotice(AfterRoom(_suspendedInput));
    }

    /// <summary>While a message covers play, the room's update opens when the message says so: its liquid, its sequences' and its projectiles' openings, and nothing of the session's.</summary>
    public override void StepBeneath() => Room.OpenUpdate(movesLiquid: true, opensProjectiles: true, opensSession: false);

    /// <summary>The message box for the next question or message waiting, or null when none is.</summary>
    /// <param name="input">The input of this update, against which a question takes a press as new.</param>
    /// <param name="followsAnother">Whether it opens as another message hands back, with play still covered.</param>
    private MessageBoxMode? NextMessage(GameInput input, bool followsAnother)
    {
        MessageBoxMode? box = null;
        if (Session.TakeQuestion() is { } question)
            box = new MessageBoxMode(this, question.Message, question.Answered) { AfterYes = question.AfterYes, HeldBefore = input, FollowsAnother = followsAnother };
        else if (Session.TakeMessage() is { } message)
            box = new MessageBoxMode(this, message.Message) { Fanfare = message.Fanfare, HoldUpdates = message.HoldUpdates, HeldBefore = input, FollowsAnother = followsAnother };
        if (box is not null)
            _handedToMessage = true;
        if (box is not null && !followsAnother)
            _firstMessage = box;
        return box;
    }

    /// <summary>
    /// Shows, or puts away, the notice asked for this update, and plays an update of the one up: a room's notice goes
    /// as the player enters an exit of it.
    /// </summary>
    private void StepNotice()
    {
        if (Session.TakeNotice() is { } asked)
        {
            if (asked.Shows)
                _notice.Show(Session, asked.Message);
            else
                _notice.Dismiss(asked.Message);
        }

        if (Room.ExitEntered is not null)
            _notice.Close();
        _notice.Step();
    }

    /// <summary>What play does of an update once the room has played all of its own.</summary>
    /// <param name="input">The input the update began with, which a message suspending it may have come after.</param>
    /// <returns>The mode in control next.</returns>
    private GameMode AfterRoom(GameInput input)
    {
        // An update that withheld what follows from the player's energy running out does not count toward the play time.
        if (_terms.CountsPlayTime && Room.EnergySettled != EmptyEnergy.Withheld)
            Session.Progress.CountPlayUpdate(Session.Definition.MostPlayUpdates);

        if (Session.TakeSaveRequest() is { } save)
        {
            // That the game has been saved at this place is itself remembered, and is in the save.
            Session.Progress.Record(SaveData.SavedAtFact(save.EntryPoint));
            Session.Saves.Write(Session.Slot, SaveData.Capture(Session, save.Room.Length > 0 ? save.Room : _roomScene, save.EntryPoint));
        }
        _hud?.Refresh(Session, Room);
        _splitView?.Refresh(Session, Room, _hud?.StripHeight ?? 0);
        StepNotice();

        // A player who began to die on this update is the game's from the next: it plays their death over this play.
        // Where others live on, the death is that one player's alone (even if it is Player 1) and play goes on
        // without them: only where every player is dead (party wipe) is the game's death / game over played.
        if (Room.PartyDiedThisUpdate || (Room.PlayersInRoom.Count <= 1 && Room.EnergySettled == EmptyEnergy.Dying))
            return Session.Definition.CreateDeathMode(this);

        // What saved a player whose energy was gone takes the place of whatever else the update began: a service that
        // wanted control wants it still and is asked again, and the pause is not given.
        bool saved = Room.EnergySettled == EmptyEnergy.Saved;
        if (_terms.ServicesMayTakeOver && !saved)
        {
            foreach (ISessionService service in Session.Services)
            {
                if (service.WantsToTakeOver && service.TakesOver(this) is { } mode)
                    return mode;
            }
        }

        // A message asked for after the room's objects had played is shown with nothing of the update left to play.
        if (NextMessage(input, followsAnother: false) is { } box)
            return box;

        // A conversation asked for on this update is had from the next, with the update played out.
        if (Session.TakeConversation() is { } conversation)
            return new ConversationMode(this, conversation);

        // An exit entered is gone through, and the pause is not given on the update that entered it.
        if (Room.ExitEntered is { } exit)
            return Session.Definition.CreateRoomTransition(this, exit);
        // A pause something of the room asked for on this update, as a station does, has control from the next, as
        // the player's has: the update that asked for it is played out first, and the messages asked for with it
        // shown.
        if (!saved && _terms.MayPause && Session.TakePauseRequest() is { } askedByRoom)
            return Session.Definition.CreatePauseMode(this, askedByRoom);
        if (!saved && PauseIsAsked())
            return Session.Definition.CreatePauseMode(this, PauseAsker.Player);
        return this;
    }

    /// <summary>
    /// The groups of things in the room that do not run this update: what the state the player is in holds still
    /// (<see cref="Player.Stops"/>) and what the room's playing sequences do
    /// (<see cref="RoomSequence.Stops"/>), unless a game's own play says otherwise.
    /// </summary>
    /// <summary>What the state of the view's player holds still, and the room's sequences: in co-operative play, only
    /// the first living player's state holds the room, as one player's does alone; another player's death pose or
    /// refilling holds nothing for everyone else.</summary>
    protected virtual Stopped WhatIsStopped() => Room.ViewPlayer.Stops | Room.StoppedBySequences;

    /// <summary>
    /// Puts co-operative players into the room for this update, before it is played: one waiting to join again whose
    /// wait is out and whose gamepad pressed Start comes back where the living are, and one whose gamepad pressed
    /// Start to join is made and arrives beside the view's player. A join the game will not yet allow waits where it
    /// was asked, until play allows it. Nothing where play is one player's, or no player waits.
    /// </summary>
    /// <summary>The players whose Start press was spent joining or coming back on the update being played: it asks
    /// for no pause beside.</summary>
    private readonly HashSet<Actors.Player> _startSpentThisUpdate = [];

    private void ConsumeCoopJoins()
    {
        _startSpentThisUpdate.Clear();
        // Only where play itself is in control: beneath a pause, a message or a passage no one joins or comes back,
        // and their presses wait kept until play is theirs again.
        if (Session.Mode is not PlayingMode || !Session.Coop || Session.CoopInputs.Count == 0)
            return;

        foreach (Actors.Player player in Room.PlayersInRoom.ToList())
        {
            if (!player.IsDeadWaiting || player.DeadWaitingFor < Room.RespawnWaitUpdates)
                continue;
            int slot = Session.PlayerSlot(player);
            bool pressed = slot >= 0 && slot < Session.CoopInputs.Count
                && Session.CoopInputs[slot].WasPressed(GameAction.Pause);
            if ((pressed || Session.CoopRespawnPressedSlots.Contains(slot)) && Room.RespawnPlayer(player))
            {
                _startSpentThisUpdate.Add(player);
                Session.CoopRespawnPressedSlots.Remove(slot);
            }
        }

        while (Session.TakePendingJoin() is { } device)
        {
            if (!Session.Definition.CoopJoinAllowed(Session, Room))
            {
                Session.RequeueJoin(device);
                break;
            }

            if (Session.AddPlayer() is not { } joined)
                break;
            Actors.Player view = Room.ViewPlayer;
            int slot = Session.PlayerSlot(joined);
            Session.CoopDeviceSlots[device] = slot;
            int shift = slot switch { 1 => -16, 2 => 16, 3 => -32, _ => 0 };
            Room.AddPlayer(joined, view.Position + PixelOffset.FromWhole(shift, 0), view.Facing);
            joined.BeInvincibleFor(120);
            _startSpentThisUpdate.Add(joined);
            Godot.GD.Print($"[coop] controller {device} joined as Player {slot + 1}");
        }
    }
}
