using Engine.Core;

namespace Engine.Input;

/// <summary>
/// The control schemes a session is played with (#5088): the one play goes by (<see cref="Play"/>) and the menus' own
/// (<see cref="Menus"/>), which are read side by side. Each update they turn what the player did into what they want
/// (<see cref="IntentsOf"/>). It is the fourth of the layers input passes through: the devices
/// (<see cref="DeviceInputSource"/>), a device's layout (<see cref="ControllerInput"/>), the player's buttons
/// (<see cref="InputMapping"/>), the schemes, and whatever reads what they answer (<see cref="GameInput"/>).
/// </summary>
/// <param name="session">The session, whose game says which schemes there are and which play goes by.</param>
public sealed class ControlSchemes(GameSession session)
{
    /// <summary>The scheme play is in this update (<see cref="BeginUpdate"/>), which settles its commands; none between updates.</summary>
    private ControlScheme? _playing;

    /// <summary>The scheme each co-operative player is in this update, which settles their commands; none between updates.</summary>
    private readonly Dictionary<Engine.Actors.Player, ControlScheme> _playingByPlayer = [];

    /// <summary>The player's buttons for the schemes' inputs.</summary>
    public InputMapping Mapping { get; } = new(session.Options, () => session.Definition.FirstScheme(session));

    /// <summary>
    /// The scheme play goes by now: the one the game says, or its first, which is its own, while a mod's failure is told of,
    /// so that no mod's code is needed to leave the screen that tells of it.
    /// </summary>
    public ControlScheme Play => session.Mode.IsOnGameControls ? session.Definition.FirstScheme(session) : session.Definition.SchemeOfPlay(session);

    /// <summary>The menus' own scheme, which answers each of the menus' intents that <see cref="Play"/> has no input for.</summary>
    public ControlScheme Menus => session.Definition.MenuScheme;

    /// <summary>The inputs of the menus' scheme that are read: those <paramref name="play"/> has none of the same name for.</summary>
    /// <param name="play">The scheme play goes by.</param>
    private IEnumerable<SchemeInput> MenuInputs(ControlScheme play) => Menus.Inputs.Where(input => !play.Has(input.Name));

    /// <summary>The inputs read now that any of <paramref name="buttons"/> gives, by name.</summary>
    /// <param name="buttons">The devices' buttons, each as a binding writes it (<see cref="Options.Bindings"/>).</param>
    public IReadOnlySet<string> InputsGivenBy(IReadOnlySet<string> buttons)
    {
        ArgumentNullException.ThrowIfNull(buttons);
        return Bound().Where(input => input.Buttons.Any(buttons.Contains)).Select(input => input.Name).ToHashSet();
    }

    /// <summary>
    /// How far each of the schemes' inputs is pushed by <paramref name="sticks"/>, by its name: one on a whole stick
    /// (<see cref="Sticks.Binding"/>) that is pushed, and no other.
    /// </summary>
    /// <param name="sticks">How far the sticks are pushed.</param>
    public IReadOnlyDictionary<string, Push> PushesGivenBy(Sticks sticks)
    {
        var pushes = new Dictionary<string, Push>(StringComparer.Ordinal);
        if (sticks == Sticks.None)
            return pushes;
        foreach ((string name, IReadOnlyList<string> buttons) in Bound())
        {
            (int x, int y) = buttons.Select(button => sticks[button]).FirstOrDefault(pushed => pushed != default);
            if ((x, y) != default)
                pushes[name] = Push.To(x, y);
        }

        return pushes;
    }

    /// <summary>The inputs of the scheme of play and the menus' beside it, each by its name with the buttons it is on.</summary>
    private IEnumerable<(string Name, IReadOnlyList<string> Buttons)> Bound()
    {
        ControlScheme play = Play;
        return play.Inputs.Select(input => (input.Name, Mapping.ButtonsOf(play, input.Name)))
            .Concat(MenuInputs(play).Select(input => (input.Name, Mapping.MenuButtonsOf(play, Menus, input.Name))));
    }

    /// <summary>What the player wants in an update, by what they did in it (<paramref name="sample"/>). Called once an update.</summary>
    /// <param name="sample">The schemes' inputs that are down and those newly pressed, the pointer, the fingers and how far the inputs on sticks are pushed.</param>
    public GameInput IntentsOf(InputSample sample) => IntentsOf(sample, Play);

    /// <summary>
    /// What the player wants in an update that a recording plays for them, whose names are the inputs of the game's first
    /// scheme: that scheme answers it, whichever the player has chosen, and settles its commands. Called once an update.
    /// </summary>
    /// <param name="recorded">What the recording holds and presses on the update (<see cref="RecordedInputSource.Next"/>).</param>
    public GameInput IntentsOfRecorded(InputSample recorded) => IntentsOf(recorded, session.Definition.FirstScheme(session));

    /// <summary>What <paramref name="player"/> wants in an update, by what their device did in it (<paramref name="sample"/>):
    /// their own scheme of play answers it in their own situation, and the menus' scheme beside it answers the pause
    /// among them, so their Start is known in play as the first player's is; the menus themselves are still played
    /// with the first player's input alone. Their scheme is the one that settles their commands this update
    /// (<see cref="CommandsOfFor"/>).</summary>
    /// <param name="sample">The schemes' inputs that are down and those newly pressed, and how far the inputs on sticks are pushed.</param>
    /// <param name="player">The player whose wants are asked.</param>
    public GameInput IntentsOfFor(InputSample sample, Engine.Actors.Player player)
    {
        ArgumentNullException.ThrowIfNull(sample);
        ArgumentNullException.ThrowIfNull(player);
        ControlScheme play = session.Definition.SchemeOfPlayFor(session, player);
        _playingByPlayer[player] = play;
        return IntentsOf(sample, play, session.Definition.SituationOfPlayer(session, player), menus: true);
    }

    /// <summary>What is wanted in an update by what was done in it, as <paramref name="play"/> and the menus' scheme answer.</summary>
    /// <param name="sample">The schemes' inputs that are down and those newly pressed, the pointer, the fingers and how far the inputs on sticks are pushed.</param>
    /// <param name="play">The scheme play is in for the update, which settles its commands.</param>
    private GameInput IntentsOf(InputSample sample, ControlScheme play)
    {
        _playing = play;
        return IntentsOf(sample, play, session.Definition.SituationOf(session), menus: true);
    }

    /// <summary>What is wanted in an update by what was done in it, as <paramref name="play"/> answers it in
    /// <paramref name="situation"/>, and the menus' scheme beside it where <paramref name="menus"/> says so.</summary>
    /// <param name="sample">The schemes' inputs that are down and those newly pressed, the pointer, the fingers and how far the inputs on sticks are pushed.</param>
    /// <param name="play">The scheme play is in for the update, which settles its commands.</param>
    /// <param name="situation">What the schemes are given of the player.</param>
    /// <param name="menus">Whether the menus' scheme answers beside <paramref name="play"/>.</param>
    private GameInput IntentsOf(InputSample sample, ControlScheme play, SchemeSituation situation, bool menus)
    {
        ArgumentNullException.ThrowIfNull(sample);
        var states = sample.Down.Union(sample.Pressed).ToDictionary(name => name, name =>
        {
            Push push = sample.Pushes.GetValueOrDefault(name);
            return new InputState(sample.Down.Contains(name), sample.Pressed.Contains(name), push.X / (float)Push.Reach, push.Y / (float)Push.Reach);
        });
        var inputs = new SchemeInputs(states);
        var intents = new SchemeIntents();
        play.Step(inputs, situation, intents);

        // The menus' scheme is told nothing of an input the other has of the same name: the intent is that one's to answer.
        if (menus)
            Menus.Step(new SchemeInputs(MenuInputs(play).ToDictionary(input => input.Name, input => inputs[input.Name])), situation, intents);
        return new GameInput(intents, sample.ButtonsPressed, sample.Pointer, sample.Touches);
    }

    /// <summary>
    /// The commands of an update of play (#5254): <paramref name="intents"/>, read of the player and any other laid over
    /// them, as the scheme play is in settles them in the player's situation as their update begins.
    /// </summary>
    /// <remarks>
    /// The scheme is the one play is in as the update began (<see cref="BeginUpdate"/>), which mods laid since have not
    /// changed.
    /// </remarks>
    /// <param name="intents">The update's intents.</param>
    /// <exception cref="InvalidOperationException">No update has begun.</exception>
    public GameInput CommandsOf(GameInput intents)
    {
        ArgumentNullException.ThrowIfNull(intents);
        ControlScheme playing = _playing ?? throw new InvalidOperationException("The commands of an update are asked for before it has begun.");
        return playing.Settle(intents, session.Definition.SituationOf(session));
    }

    /// <summary>The commands of <paramref name="player"/>'s update of play: their intents, as their scheme settles them in
    /// their situation as their update begins.</summary>
    /// <param name="intents">The update's intents for them.</param>
    /// <param name="player">The player whose commands are asked.</param>
    public GameInput CommandsOfFor(GameInput intents, Engine.Actors.Player player)
    {
        ArgumentNullException.ThrowIfNull(intents);
        ArgumentNullException.ThrowIfNull(player);
        ControlScheme playing = _playingByPlayer.GetValueOrDefault(player) ?? session.Definition.SchemeOfPlayFor(session, player);
        return playing.Settle(intents, session.Definition.SituationOfPlayer(session, player));
    }

    /// <summary>
    /// The update begins: the scheme play is in, which settles its commands, is the one that read its input, or else the
    /// one play is in now, read here.
    /// </summary>
    public void BeginUpdate() => _playing ??= Play;

    /// <summary>The update is over: the schemes that read its inputs are forgotten.</summary>
    public void EndUpdate()
    {
        _playing = null;
        _playingByPlayer.Clear();
    }
}
