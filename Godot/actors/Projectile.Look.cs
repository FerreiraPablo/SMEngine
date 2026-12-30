using Engine.Content;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Engine.Actors;

public partial class Projectile
{
    /// <summary>The pixels the light it carries reaches, about its place; null for one that carries none.</summary>
    public virtual PixelRect? Lit => _settings.Light is { } light ? World.IGivesLight.Box(Position, light) : null;

    /// <summary>Shows the pictures of one place in other colours.</summary>
    /// <param name="source">The folder of the pictures, or one picture's path.</param>
    /// <param name="swaps">Each colour changed, with what it is shown as; none to show them as they are.</param>
    public virtual void Recolour(string source, IReadOnlyList<Shared.ColourSwap> swaps) => _visual?.Recolour(source, swaps);

    /// <summary>Whether it shows a picture of a place now.</summary>
    /// <param name="place">The folder of the pictures, or one picture's path.</param>
    /// <returns>True while the picture it shows is one of them.</returns>
    public virtual bool ShowsPicturesIn(string place) => _visual?.ShowsPicturesIn(place) ?? false;

    /// <summary>Turns its picture from the nearest of the eight ways, which it is drawn as, to its heading; one with no heading is as it is drawn.</summary>
    protected virtual void ShowHeading()
    {
        if (_visual is not null)
            _visual.Rotation = _heading is { } sent ? Heading.Of(sent.Along.NearestOfEight).StepsTo(sent.Along) * MathF.Tau / Heading.PerTurn : 0;
    }

    /// <summary>
    /// How far its picture is turned about its middle, in degrees clockwise, on the game's own pixels, until it is launched anew:
    /// for one that goes another way than its picture is drawn, as a level beam sent at a slant. What it meets is not turned.
    /// </summary>
    public virtual int Lean
    {
        get => _lean;
        set
        {
            _lean = value;
            if (_visual is not null)
                _visual.Lean = value;
        }
    }

    /// <summary>
    /// The data file a look draws it by (#5311): that of the kind of shot it was launched from (<see cref="ShotFile"/>), or its
    /// kind's own, where its kind has one a look may draw it by; none for the rest, which are drawn as they are.
    /// </summary>
    protected virtual string LookFile => ShotFile;

    /// <summary>The data file of the kind of shot it was launched from (<see cref="ShotType.File"/>), as
    /// <c>player/shots/bomb_burst.json</c>; none for one launched otherwise.</summary>
    internal virtual string ShotFile { get; set; } = "";

    /// <summary>What a look draws it by: its data file's name, as <c>bomb_burst</c> for <c>player/shots/bomb_burst.json</c>.</summary>
    /// <remarks>A projectile's is its data file's name (<see cref="LookFile"/>), as <c>bomb_burst</c> for
    /// <c>player/shots/bomb_burst.json</c> or <c>glass_shard</c> for <c>bosses/glass_shard.json</c>; none where it has
    /// none.</remarks>
    public virtual string LookName => Path.GetFileNameWithoutExtension(LookFile);

    /// <summary>Whether its picture is shown, rather than made clear while a look draws in its place (#5311): one a look draws so the game's own looks pass over.</summary>
    internal virtual bool ShowsOwnPicture => _showsOwn;

    /// <summary>Its picture is shown, or made clear, as the look that draws in its place has it (#5311).</summary>
    /// <param name="shown">True to show it; false to make it clear while the look draws in its place.</param>
    public virtual void ShowOwn(bool shown)
    {
        if (_showsOwn == shown)
            return;
        _showsOwn = shown;
        _visual?.Tint(shown ? Colors.White : new Color(1, 1, 1, 0));
    }

    /// <summary>What a look sees of it.</summary>
    public virtual object Seen => _seen ??= new Engine.Looks.SeenShot(this);

    /// <summary>Which step of its timeline it shows now, counted from nought; none where it plays none: for a look drawn in its place.</summary>
    internal virtual int? ShownStep => _timeline?.StepIndex;

    /// <summary>The data file of the timeline it plays now; empty where it plays none, or one of no file: for a look drawn in its place.</summary>
    internal virtual string ShownTimeline => _timeline?.Timeline.File ?? "";

    /// <summary>The data file of the timeline its settings give it, with nothing left to fill in; empty where they give none.</summary>
    public virtual string OwnTimeline => _settings.Timeline is { Length: > 0 } file ? Named(file) : "";

    /// <summary>The picture it shows now, as a look is handed one, fixed as it is now; none while it shows none: for a look drawn in its place.</summary>
    internal virtual Engine.Looks.SeenPicture? ShownSeen => _visual is { } visual && _room is { } room ? Engine.Looks.SeenPicture.Of(visual, room) : null;

    /// <summary>Counts what it leaves behind it from the first again.</summary>
    protected virtual void RestartTrail() => _trailLeft = _trail.Length > 0 ? ProjectileTrail.Read(Room.Content, Named(_trail)).FirstAfter : 0;

    /// <summary>
    /// Leaves what is due behind it, by the step of its timeline it showed as the update began and where it was then. Each
    /// is an effect that stands where the projectile does, and holds none of the room's places.
    /// </summary>
    /// <param name="room">The room the effects are left in.</param>
    protected virtual void LeaveTrail(Room room)
    {
        if (_trailLeft == 0 || --_trailLeft > 0)
            return;
        ProjectileTrail trail = ProjectileTrail.Read(room.Content, Named(_trail));
        _trailLeft = trail.Every;
        if (_timeline is not { } shown)
            return;
        foreach ((string effect, PixelOffset at) in trail.Steps[shown.StepIndex])
        {
            // What it leaves past the room's edges is not seen either (HidePastEdges), nor so near one that it would show past it.
            PixelPosition stands = Position + at;
            int near = room.Terrain.TileSize / 2;
            Effect left = Effect.Of(FrameTimeline.Read(room.Content, effect), stands, standing: _settings.Standing);
            left.Visible = stands.X.Whole >= near && stands.Y.Whole >= near && stands.X.Whole <= room.Terrain.WidthInPixels - near && stands.Y.Whole <= room.Terrain.HeightInPixels - near;
            room.Spawn(left);
        }
    }

    /// <summary>Starts the projectile on another timeline, by its data file.</summary>
    /// <param name="file">The timeline's data file, by its path, as "effects/dud_shot.json".</param>
    protected virtual void PlayTimeline(string file)
    {
        _timeline = new TimelinePlayer(FrameTimeline.Read(Room.Content, Named(file)));
        _visual?.Show(_timeline.Current);
    }

    /// <summary>Stops showing the projectile and playing its timeline. It goes on being there, unseen.</summary>
    protected virtual void StopShowing()
    {
        _timeline = null;
        _visual?.Show("");
    }

    /// <summary>
    /// Hides what it shows as soon as any of its picture is past an edge of the room it is going out over: a display wider or
    /// taller than the room shows black there, as rock, which a shot that no wall stops would be seen to fly through. One
    /// that comes in over an edge is shown. It goes on as it would, unseen.
    /// </summary>
    protected virtual void HidePastEdges()
    {
        if (_room is not { } room || _visual is not { ShownPicture: { } picture } visual)
            return;
        Vector2 half = picture.GetSize() / 2, middle = new Vector2(Position.X.Whole, Position.Y.Whole) + visual.ShownMiddle;
        bool left = Velocity.X.IsNegative, up = Velocity.Y.IsNegative;
        bool past = (left ? middle.X - half.X < 0 : !Velocity.X.IsZero && middle.X + half.X > room.Terrain.WidthInPixels)
            || (up ? middle.Y - half.Y < 0 : !Velocity.Y.IsZero && middle.Y + half.Y > room.Terrain.HeightInPixels);
        if (past == _pastEdges)
            return;
        _pastEdges = past;
        foreach (Node child in GetChildren())
        {
            if (child is CanvasItem shown)
                shown.Visible = !past;
        }
    }

    /// <summary>Puts its node where it is, so that it is drawn there.</summary>
    public virtual void ShowPosition() => EntityNode.Show(this, Position);

    /// <summary>The name of the way a projectile launched at <paramref name="velocity"/> is going, for choosing its picture.</summary>
    /// <param name="velocity">Its speed across and down; only the signs count, and no speed at all reads as "right".</param>
    /// <returns>One of the eight ways, as "up_left" or "down".</returns>
    protected virtual string DirectionName(PixelVelocity velocity)
    {
        int across = velocity.X.IsZero ? 0 : velocity.X.IsNegative ? -1 : 1;
        int down = velocity.Y.IsZero ? 0 : velocity.Y.IsNegative ? -1 : 1;
        return (across, down) switch
        {
            (1, -1) => "up_right",
            (0, -1) => "up",
            (-1, -1) => "up_left",
            (-1, 0) => "left",
            (-1, 1) => "down_left",
            (0, 1) => "down",
            (1, 1) => "down_right",
            _ => "right",
        };
    }
}
