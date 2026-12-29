using Engine.Input;
using Engine.Shared;
using Engine.Values;

namespace Engine.Actors;

/// <summary>
/// The conditions the player is in: things done to them that last a while and take something from them, each by its
/// name in their values (<see cref="PlayerValues.Conditions"/>), which say what it takes. Several hold at once. One
/// holds for a number of updates (<see cref="Begin"/>), or for as long as whatever gave it keeps it
/// (<see cref="Hold"/>, <see cref="LetGo"/>), or both: it is over when its time has run out and nothing keeps it.
/// </summary>
/// <remarks>
/// A condition changes what the player's input asks of the state they are in, and never the state: one that is held or
/// knocked back is asked nothing by its input already, and the condition goes on beneath it. The input is changed, and
/// the time counted, once an update, as the player's update begins (<see cref="Player.BeginUpdate"/>): a condition begun
/// for a number of updates changes that many updates' input. What keeps one is a thing of the room, so every one kept
/// is let go as the room is left; one with time left goes on into the next room.
/// </remarks>
public sealed class PlayerConditions
{
    /// <summary>One condition the player is in.</summary>
    private sealed class Entry(string name, PlayerConditionData data)
    {
        /// <summary>Its name.</summary>
        public string Name { get; } = name;

        /// <summary>What it takes.</summary>
        public PlayerConditionData Data { get; } = data;

        /// <summary>The updates left of its time.</summary>
        public Countdown Left { get; set; }

        /// <summary>Whatever keeps it.</summary>
        public List<object> Keepers { get; } = [];

        /// <summary>The place it steers toward; null for none.</summary>
        public PixelPosition? Toward { get; set; }
    }

    /// <summary>The player whose conditions these are.</summary>
    private readonly Player _player;

    /// <summary>The conditions they are in, in the order they began.</summary>
    private readonly List<Entry> _active = [];

    /// <summary>The way a condition last steered them, so that the first update of a way is a press of it.</summary>
    private GameAction? _steeredLast;

    /// <summary>The conditions of <paramref name="player"/>, who is in none.</summary>
    /// <param name="player">The player.</param>
    public PlayerConditions(Player player) => _player = player ?? throw new ArgumentNullException(nameof(player));

    /// <summary>The names of the conditions the player is in, in the order they began.</summary>
    public IEnumerable<string> Active => _active.Select(entry => entry.Name);

    /// <summary>What the conditions the player is in ask to have shown (<see cref="PlayerConditionData.Shows"/>), in the order they began.</summary>
    public IEnumerable<string> Shown => _active.Where(entry => entry.Data.Shows is { Length: > 0 }).Select(entry => entry.Data.Shows!);

    /// <summary>Whether a condition the player is in takes their control.</summary>
    public bool TakeControl => _active.Exists(entry => entry.Data.TakesControl == true);

    /// <summary>How many times the conditions the player is in halve their movement across, all together.</summary>
    public int SpeedHalvings => _active.Sum(entry => entry.Data.SpeedHalvings ?? 0);

    /// <summary>Whether the player is in the condition <paramref name="name"/>.</summary>
    /// <param name="name">The condition's name.</param>
    public bool Has(string name) => Find(name) is not null;

    /// <summary>How many updates are left of the time of the condition <paramref name="name"/>: none for one the player is not in, or is in only for as long as it is kept.</summary>
    /// <param name="name">The condition's name.</param>
    public int UpdatesLeft(string name) => Find(name)?.Left.Remaining ?? 0;

    /// <summary>
    /// Puts the player in <paramref name="name"/> for <paramref name="updates"/> updates. One they are in already for
    /// longer keeps its time.
    /// </summary>
    /// <param name="name">The condition, by its name in the player's values.</param>
    /// <param name="updates">How many updates it holds for, more than none.</param>
    /// <param name="toward">The place it steers them toward, for one that steers; null to leave what it has.</param>
    /// <exception cref="InvalidOperationException">The player's values have no condition of that name.</exception>
    public void Begin(string name, int updates, PixelPosition? toward = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(updates);
        Entry entry = Enter(name, toward);
        if (updates > entry.Left.Remaining)
            entry.Left = Countdown.Of(updates);
    }

    /// <summary>
    /// Puts the player in <paramref name="name"/> for as long as <paramref name="keeper"/> keeps it: until it lets go
    /// (<see cref="LetGo"/>) or the room is left. Called again by the same keeper, it only gives the place anew.
    /// </summary>
    /// <param name="name">The condition, by its name in the player's values.</param>
    /// <param name="keeper">Whatever keeps it: a thing of the room.</param>
    /// <param name="toward">The place it steers them toward, for one that steers; null to leave what it has.</param>
    /// <exception cref="InvalidOperationException">The player's values have no condition of that name.</exception>
    public void Hold(string name, object keeper, PixelPosition? toward = null)
    {
        ArgumentNullException.ThrowIfNull(keeper);
        Entry entry = Enter(name, toward);
        if (!entry.Keepers.Contains(keeper))
            entry.Keepers.Add(keeper);
    }

    /// <summary>Has <paramref name="keeper"/> keep <paramref name="name"/> no longer: the condition is over unless it has time left or another keeps it.</summary>
    /// <param name="name">The condition's name.</param>
    /// <param name="keeper">What kept it.</param>
    public void LetGo(string name, object keeper)
    {
        if (Find(name) is not { } entry)
            return;
        entry.Keepers.Remove(keeper);
        Settle();
    }

    /// <summary>Ends <paramref name="name"/> outright, whatever time it has left and whatever keeps it.</summary>
    /// <param name="name">The condition's name.</param>
    public void End(string name) => _active.RemoveAll(entry => entry.Name == name);

    /// <summary>Has every keeper let go, as the room they are things of is left: what has time left goes on.</summary>
    public void LetGoAll()
    {
        foreach (Entry entry in _active)
            entry.Keepers.Clear();
        Settle();
    }

    /// <summary>Ends every condition the player is in.</summary>
    public void EndAll() => _active.Clear();

    /// <summary>
    /// What <paramref name="input"/> asks of the player through the conditions they are in: nothing where one takes
    /// their control; otherwise with each one's swaps made, in the order the conditions began, and then the way toward
    /// the place of the last that steers them held in place of left and right.
    /// </summary>
    /// <param name="input">What the player holds and presses on this update.</param>
    /// <returns>The input their state is asked with.</returns>
    internal GameInput Applied(GameInput input)
    {
        if (_active.Count == 0)
            return input;
        if (TakeControl)
        {
            _steeredLast = null;
            return GameInput.None;
        }

        foreach (Entry entry in _active)
        {
            if (entry.Data.Swaps is { Count: > 0 } swaps)
                input = Swapped(input, swaps);
        }

        GameAction? steered = null;
        if (_active.FindLast(entry => entry.Data.SteersToward == true && entry.Toward is not null) is { Toward: { } place })
        {
            input = input.Without(GameAction.Left).Without(GameAction.Right);
            int across = place.X.Whole - _player.Position.X.Whole;
            if (across != 0)
            {
                GameAction way = across > 0 ? GameAction.Right : GameAction.Left;
                input = input.With([way], _steeredLast == way ? [] : [way]);
                steered = way;
            }
        }

        _steeredLast = steered;
        return input;
    }

    /// <summary>Counts an update off each condition's time, and ends those whose time is out that nothing keeps.</summary>
    internal void Step()
    {
        foreach (Entry entry in _active)
            entry.Left = entry.Left.Stepped();
        Settle();
    }

    /// <summary><paramref name="input"/> with each action <paramref name="swaps"/> names read as the one it gives.</summary>
    private static GameInput Swapped(GameInput input, Dictionary<string, string> swaps)
    {
        GameInput swapped = input;
        foreach (string from in swaps.Keys)
            swapped = swapped.Without(new GameAction(from));
        foreach ((string from, string to) in swaps)
        {
            GameAction was = new(from), read = new(to);
            if (input.IsHeld(was))
                swapped = swapped.With(read, input.PushOf(was));
            if (input.WasPressed(was))
                swapped = swapped.With([], [read]);
        }

        return swapped;
    }

    /// <summary>The condition named, that the player is in; null for one they are not.</summary>
    private Entry? Find(string name) => _active.Find(entry => entry.Name == name);

    /// <summary>The condition named, begun if the player was not in it, with its place given where one is.</summary>
    private Entry Enter(string name, PixelPosition? toward)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        Entry? entry = Find(name);
        if (entry is null)
        {
            if (_player.Values.Conditions?.GetValueOrDefault(name) is not { } data)
                throw new InvalidOperationException($"The player's values have no condition named \"{name}\".");
            entry = new Entry(name, data);
            _active.Add(entry);
        }

        if (toward is not null)
            entry.Toward = toward;
        return entry;
    }

    /// <summary>Ends the conditions whose time is out that nothing keeps.</summary>
    private void Settle() => _active.RemoveAll(entry => entry.Left.IsOver && entry.Keepers.Count == 0);
}
