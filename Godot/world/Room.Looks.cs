using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Engine.World;

public partial class Room
{
    /// <summary>
    /// A place in the room of a thing only looked at (<see cref="Engine.Looks.IOnlyLook"/>, #5311), and the thing while it is made;
    /// and, where whoever placed it gave it, what a look that takes its place sees of the thing that would be made there.
    /// </summary>
    /// <param name="name">The thing's name in the room's file.</param>
    /// <param name="lookName">What a look's <c>load_</c> function names it by.</param>
    /// <param name="make">Makes the thing, not yet in the room.</param>
    /// <param name="presentWhen">The condition it is there on; null for always.</param>
    /// <param name="following">The names of the things the room's file gives after it, in order.</param>
    /// <param name="see">Makes what a look sees of the thing in its stead; null where the look is only handed its name.</param>
    internal sealed class OnlyLookPlace(string name, string lookName, Func<Node> make, Condition? presentWhen, IReadOnlyList<string> following, Func<object>? see)
    {
        /// <summary>What a look sees of the thing, once asked.</summary>
        private object? _seen;

        /// <summary>When it is there; null for always. A place whose condition is false as the room is set up is no place of it.</summary>
        public Condition? PresentWhen { get; } = presentWhen;

        /// <summary>The names of the things the room's file gives after it, in order: it is made in front of the first of them there is.</summary>
        public IReadOnlyList<string> Following { get; } = following;

        /// <summary>The thing's name in the room.</summary>
        public string Name { get; } = name;

        /// <summary>The name a look takes its place by, after <c>load_</c>.</summary>
        public string LookName { get; } = lookName;

        /// <summary>Makes the thing as the room's file says.</summary>
        public Func<Node> Make { get; } = make;

        /// <summary>The thing while it is made; none while a look takes its place.</summary>
        public Node? Made { get; set; }

        /// <summary>
        /// What a look that takes its place sees of the thing that would be made there, a thing of a kind that is a look's, made the
        /// first time a look asks for it and the same after; none where whoever placed it gave none, and the look is handed the
        /// place's name.
        /// </summary>
        public object? Seen => _seen ??= see?.Invoke();
    }

    /// <summary>The places of things only looked at, in the order the room's file gives them; as the room is set up, those whose condition is false are dropped.</summary>
    private readonly List<OnlyLookPlace> _onlyLooks = [];

    /// <summary>The places of the things only looked at that the room's file gives, which a look may take.</summary>
    internal IReadOnlyList<OnlyLookPlace> OnlyLooks => _onlyLooks;

    /// <summary>
    /// Gives the room the place of a thing only looked at, named <paramref name="name"/>, which a look takes by <c>load_</c> and
    /// <paramref name="lookName"/>, and which <paramref name="make"/> makes where none does; a look that takes it is handed what
    /// <paramref name="see"/> makes, what a look sees of the thing that would be made, made only once a look asks for it, or, with
    /// none, the place's name.
    /// </summary>
    /// <param name="name">The thing's name in the room's file.</param>
    /// <param name="lookName">What a look's <c>load_</c> function names it by.</param>
    /// <param name="make">Makes the thing, not yet in the room.</param>
    /// <param name="presentWhen">The condition it is there on, asked as the room is set up; null for always.</param>
    /// <param name="following">The names of the things the room's file gives after it, in order; null for none.</param>
    /// <param name="see">Makes what a look sees of the thing in its stead; null for a look handed only its name.</param>
    internal void PlaceOnlyLook(string name, string lookName, Func<Node> make, Condition? presentWhen = null, IReadOnlyList<string>? following = null, Func<object>? see = null) =>
        _onlyLooks.Add(new OnlyLookPlace(name, lookName, make, presentWhen, following ?? [], see));

    /// <summary>
    /// The things only looked at that the room's file gives just before <paramref name="before"/> among the room's things, or
    /// after all of them for none, enter the room as those things do, in their turn, so that each reads the room and its chance
    /// as they stand then and is there for the room's first picture: all but those a look of a mod's may take the place of,
    /// which are settled once the looks begin.
    /// </summary>
    /// <param name="before">The child of the room about to enter; null once all have.</param>
    private void EnterOnlyLooks(Node? before)
    {
        foreach (OnlyLookPlace place in _onlyLooks)
        {
            if (place.Made is null && ReferenceEquals(NextAfter(place), before) && !Looks!.MayTake(place.LookName))
                MakeOnlyLook(place);
        }
    }

    /// <summary>The first of the room's things there is that its file gives after <paramref name="place"/>; none where there is none.</summary>
    /// <param name="place">The place of the thing only looked at, which knows what the file gives after it.</param>
    private Node? NextAfter(OnlyLookPlace place)
    {
        foreach (string after in place.Following)
        {
            if (GetNodeOrNull(after) is { } next && next.GetParent() == this)
                return next;
        }

        return null;
    }

    /// <summary>Makes the thing of <paramref name="place"/> and takes it into the room, as no look takes its place now.</summary>
    /// <param name="place">One of the room's places of things only looked at.</param>
    /// <returns>The thing: the one already there, where it had been made.</returns>
    /// <exception cref="InvalidOperationException">It is of a kind no thing only looked at is: it is a look of the room's (a <see cref="RoomEffect"/>) or a picture.</exception>
    internal Node MakeOnlyLook(OnlyLookPlace place)
    {
        if (place.Made is { } already)
            return already;
        Node made = place.Make();
        if (made is IRoomEntity or RoomExit or Trigger or Engine.World.Liquid or Engine.World.Backdrop or RoomSequence)
        {
            made.Free();
            throw new InvalidOperationException($"\"{place.Name}\" is only looked at, and a thing only looked at is a look of the room's or a picture, never a {made.GetType().Name}.");
        }

        // Where the room's file gives it among the room's things, so that it is drawn among them as it was.
        AddChild(made);
        if (NextAfter(place) is { } next)
            MoveChild(made, next.GetIndex());

        if (made is RoomEffect effect)
        {
            effect.Setup(this);
            Keep(effect);
        }

        place.Made = made;
        Holds(made);
        return made;
    }

    /// <summary>Lets go of the thing of <paramref name="place"/>, as a look takes its place now.</summary>
    /// <param name="place">The place, which stays the room's; with nothing made there, nothing is done.</param>
    internal void LetGoOfOnlyLook(OnlyLookPlace place)
    {
        if (place.Made is not { } made)
            return;
        if (made is RoomEffect effect)
        {
            _roomEffects.Remove(effect);
            _quakes.RemoveAll(quake => ReferenceEquals(quake, effect));
        }
        RemoveChild(made);
        made.Free();
        place.Made = null;
    }

    /// <summary>The looks shown in the room (#5311), made as it is set up; none before it is.</summary>
    internal Engine.Looks.LookHost? Looks { get; private set; }

    /// <summary>The looks of the game's own the room holds, each joined as it came into the room and gone as it left.</summary>
    private readonly List<Engine.Looks.ILook> _ownLooks = [];

    /// <inheritdoc cref="_ownLooks"/>
    internal IReadOnlyList<Engine.Looks.ILook> OwnLooks => _ownLooks;

    /// <summary>
    /// A look of the game's own comes into the room (#5311), once, as it enters it: it joins the room's looks once they have
    /// begun; before then, they take it up as they begin. Nothing is added to the room for it, so that it may come in
    /// whenever it does, as the room itself comes onto the stage among them.
    /// </summary>
    /// <param name="look">The look, which the room steps and draws with the rest until <see cref="LeaveLook"/>.</param>
    public void JoinLook(Engine.Looks.ILook look)
    {
        ArgumentNullException.ThrowIfNull(look);
        _ownLooks.Add(look);
        if (Looks is { HasBegun: true } looks)
            looks.Join(look);
    }

    /// <summary>A look of the game's own leaves the room (#5311), once, as it goes out of it.</summary>
    /// <param name="look">The look that joined (<see cref="JoinLook"/>).</param>
    public void LeaveLook(Engine.Looks.ILook look)
    {
        _ownLooks.Remove(look);
        Looks?.Leave(look);
    }

    /// <summary>
    /// An effect, a projectile or a drop that comes into the room in play is drawn in its place by any look that gives <c>draw_</c>
    /// and its name (#5311), from the next frame shown, until it goes out of the room, its name found once for each data file such
    /// things are made from (<paramref name="file"/>), or for each name where all of a kind share one, as drops do. Where no look
    /// gives it, as with no mod on, nothing is kept of it.
    /// </summary>
    /// <param name="thing">What came into the room.</param>
    /// <param name="file">The data file it was made from, or the name all of its kind share.</param>
    internal void JoinDrawn(Engine.Looks.IDrawnByLook thing, string file) => Looks?.JoinDrawn(thing, file);

    /// <summary>
    /// A part of one of the room's things that comes into it in play, as a great blast's oval, is drawn in its place by
    /// any look that gives <c>draw_</c> and <paramref name="name"/>, the part's own name, as a thing itself is
    /// (<see cref="JoinDrawn(Engine.Looks.IDrawnByLook, string)"/>), until it is let go of (<see cref="LeaveDrawn"/>): then
    /// <paramref name="part"/> makes what a look draws of <paramref name="of"/>. Where no look gives it, as with no mod on,
    /// <paramref name="part"/> is never asked, and nothing is made.
    /// </summary>
    /// <typeparam name="T">The kind of thing the part is of.</typeparam>
    /// <param name="name">The part's own name, which follows <c>draw_</c>.</param>
    /// <param name="of">The thing the part is of, handed to <paramref name="part"/>.</param>
    /// <param name="part">Makes what a look draws, only where one gives the function.</param>
    internal void JoinDrawn<T>(string name, T of, Func<T, Engine.Looks.IDrawnByLook> part) => Looks?.JoinDrawn(name, of, part);

    /// <summary>
    /// A thing joined to be drawn in its place (<see cref="JoinDrawn{T}"/>) that is a part of one of the room's things, not the thing
    /// itself, goes out of the room with its thing: drawn by a look no more. Where none was drawn so, as with no mod on, nothing is done.
    /// </summary>
    /// <param name="thing">The part, as it was made to be drawn.</param>
    internal void LeaveDrawn(Engine.Looks.IDrawnByLook thing) => Looks?.LeaveDrawn(thing);

    /// <summary>
    /// Makes a thing only looked at that the game makes in play (#5311) through the room's looks, as the room's places of
    /// things only looked at are made: the highest look shown that gives <c>load_</c> and <paramref name="name"/> is called in
    /// its place, handed what it is the look of as a look sees it, which <paramref name="see"/> makes of
    /// <paramref name="of"/>; where none gives it, or one asks for it (<c>draw_base()</c>), <paramref name="make"/> makes the
    /// game's own of <paramref name="of"/>, whatever that is: a node in the tree, a part of a scene of its maker's, or the
    /// maker's own look switched on. Where no look gives it, as with no mod on, <paramref name="see"/> is never asked, and
    /// nothing is made but the game's own: both are given all they work from in <paramref name="of"/>, and hold nothing. A look of the game's own it makes joins the
    /// room's looks as it comes into the room (<see cref="JoinLook"/>). Before the room is set up, <paramref name="make"/>
    /// makes it at once. A look's <c>load_</c> is called here, within the update the thing is made in, and
    /// its failure passes to whoever asks: so it is asked for from the game's own code, never from a call of Godot's
    /// (<c>_Ready</c>), which no failure passes out of.
    /// </summary>
    /// <typeparam name="T">The kind of what both makers work from.</typeparam>
    /// <param name="name">What a look's <c>load_</c> function names it by.</param>
    /// <param name="of">All that <paramref name="see"/> and <paramref name="make"/> work from.</param>
    /// <param name="see">Makes what a look sees of it.</param>
    /// <param name="make">Makes the game's own, and puts it wherever it belongs.</param>
    /// <exception cref="Engine.Scripting.ModCodeException">A look's code failed.</exception>
    public void LoadLook<T>(string name, T of, Func<T, object> see, Action<T> make)
    {
        ArgumentNullException.ThrowIfNull(see);
        ArgumentNullException.ThrowIfNull(make);
        if (Looks is { } looks)
            looks.Load(name, of, see, make);
        else
            make(of);
    }

    /// <summary>
    /// Makes a part of a thing only looked at that is kept while <paramref name="holder"/> stands (#5311), as a lamp of a liquid,
    /// through the room's looks as a thing made in play is (<see cref="LoadLook"/>), handed what <paramref name="see"/> makes of
    /// <paramref name="of"/>, and keeps it settled as the room's places
    /// of things only looked at are: should the look that took its place stop being shown, as the display changes,
    /// <paramref name="make"/> makes the game's own, and <paramref name="letGo"/> lets go of it again as a look shown takes its
    /// place again, which is loaded anew. Where no look gives <c>load_</c> and <paramref name="name"/>, as with no mod on, the
    /// game's own is made, <paramref name="see"/> is never asked, and nothing is kept. Before the room is set up, <paramref name="make"/> makes it at once.
    /// </summary>
    /// <typeparam name="T">The kind of what the makers work from.</typeparam>
    /// <param name="holder">The thing the part belongs to, which it is kept as long as.</param>
    /// <param name="name">What a look's <c>load_</c> function names it by.</param>
    /// <param name="of">All that the other three work from.</param>
    /// <param name="see">Makes what a look sees of it.</param>
    /// <param name="make">Makes the game's own.</param>
    /// <param name="letGo">Takes the game's own away again.</param>
    /// <exception cref="Engine.Scripting.ModCodeException">A look's code failed.</exception>
    public void HoldLook<T>(Node holder, string name, T of, Func<T, object> see, Action<T> make, Action<T> letGo)
    {
        ArgumentNullException.ThrowIfNull(holder);
        ArgumentNullException.ThrowIfNull(see);
        ArgumentNullException.ThrowIfNull(make);
        ArgumentNullException.ThrowIfNull(letGo);
        if (Looks is { } looks)
            looks.Hold(holder, name, of, see, make, letGo);
        else
            make(of);
    }

    /// <summary>
    /// Whether any of the room's looks shown now answers what happens, a signal or a cue (#5311): asked before anything is worked out for a signal
    /// (<see cref="Signal"/>), so that where none is, as with no mod on, nothing is gathered, made or worked out for one.
    /// </summary>
    internal bool TellsLooks => Looks is { Listens: true };

    /// <summary>
    /// Tells the room's looks, after this update, that the signal <paramref name="name"/> (<see cref="Engine.Looks.LookSignals"/>)
    /// happened at <paramref name="at"/>, with its <paramref name="facts"/> as they are now. Asked only where they are told
    /// what happens (<see cref="TellsLooks"/>).
    /// </summary>
    /// <param name="name">The signal's name, one of <see cref="Engine.Looks.LookSignals"/>.</param>
    /// <param name="at">Where in the room it happened.</param>
    /// <param name="facts">The signal's own record of what happened, fixed now.</param>
    internal void Signal(string name, PixelPosition at, object facts) => Looks!.Tell(new Engine.Looks.LookSignal(name, at.X.ToNumber(), at.Y.ToNumber(), facts, IsCue: false));
}
