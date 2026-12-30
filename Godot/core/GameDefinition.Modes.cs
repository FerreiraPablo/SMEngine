using Engine.Configuration;
using Engine.Ui;
using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Engine.Core;

public abstract partial class GameDefinition
{
    /// <summary>Makes the mode a new session starts in: the screen the game starts on.</summary>
    public abstract GameMode CreateFirstMode();

    /// <summary>
    /// Makes the mode laid over play for a pause: one the player asked for by their input, or one something of the
    /// room asked for (<see cref="GameSession.RequestPause"/>), as <paramref name="askedBy"/> says. Plainly a
    /// <see cref="PausedMode"/>, which holds play until the pause is pressed again.
    /// </summary>
    public virtual GameMode CreatePauseMode(PlayingMode playing, PauseAsker askedBy) => new PausedMode(playing);

    /// <summary>
    /// Whether the pause may be asked for on this update of play in <paramref name="room"/>, over and above what play
    /// itself asks of the player.
    /// </summary>
    public virtual bool PauseMayBeAsked(GameSession session, World.Room room) => true;

    /// <summary>
    /// Makes the mode a new game begins in, for <paramref name="session"/>: play in the first room, or whatever the game
    /// shows first.
    /// </summary>
    /// <param name="session">The session, its progress and its player begun afresh.</param>
    public abstract GameMode CreateModeForNewGame(GameSession session);

    /// <summary>
    /// What the game does in place of play when <paramref name="arguments"/>, those it was started with, ask for a
    /// step of its own, as a launcher may of a game it installs: the program's exit code, or null, plainly, to play.
    /// </summary>
    /// <param name="arguments">The game's own arguments, without Godot's.</param>
    /// <param name="settings">The player's settings, as kept from an earlier time.</param>
    public virtual int? StepInPlaceOfPlay(IReadOnlyList<string> arguments, IConfiguration settings) => null;

    /// <summary>
    /// What the game shows before it is prepared to be played, where it has something of its own to do first: the loop
    /// adds the node it gives, and the node calls <paramref name="then"/>, once, on the main thread, when it is done and
    /// has taken itself away. Plainly none, and the start goes on at once.
    /// </summary>
    /// <param name="settings">The player's settings, as kept from an earlier time.</param>
    /// <param name="then">Goes on with the start. It is called only by a node given, never where there is none.</param>
    public virtual Godot.Node? SetupBeforePlay(IConfiguration settings, Action then) => null;

    /// <summary>
    /// Makes the mode that plays the player's death. It takes control on the update the player begins to die, and is
    /// given the play it takes over from, which it may go on playing beneath itself. Plainly a <see cref="LoadingMode"/>:
    /// play is taken up from what is saved, or from the beginning.
    /// </summary>
    public virtual GameMode CreateDeathMode(PlayingMode playing) => new LoadingMode();

    /// <summary>
    /// Makes the mode that takes the player from the room being played through <paramref name="exit"/> to the room it
    /// leads to, and hands play back there. The engine notices the player in a way out and knows where it leads and
    /// where they arrive; how a game passes between its rooms is the game's own. Plainly a <see cref="RoomPassageMode"/>:
    /// a cut to the room it leads to. The engine has two more a game may make here: a fade
    /// (<see cref="FadePassageMode"/>) and a scroll from the one room into the other (<see cref="ScrollPassageMode"/>).
    /// </summary>
    public virtual GameMode CreateRoomTransition(PlayingMode playing, RoomExit exit) => new RoomPassageMode(playing, exit);

    /// <summary>
    /// Makes the mode that tells the player of <paramref name="failure"/>, which stopped play, and goes on to the title or
    /// the mods from there (#4974). Plainly the game has no screen for it, and ends with the failure.
    /// </summary>
    /// <param name="session">The game that was stopped.</param>
    /// <param name="failure">What went wrong, in which mod.</param>
    /// <exception cref="ModException">The game has no screen that tells of a mod's failure.</exception>
    public virtual GameMode CreateModFailureMode(GameSession session, ModFailure failure) => throw new ModException(failure);
}
