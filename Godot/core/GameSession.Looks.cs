using Engine.Configuration;
using Engine.Actors;
using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;

namespace Engine.Core;

public sealed partial class GameSession
{
    /// <summary>How long one update of the look clock lasts, in its seconds: how far a look that moves by it moves at each step.</summary>
    public const float LookClockStep = 1f / 60;

    /// <summary>The updates after which <see cref="PlaySeconds"/> comes round to nought: four hours.</summary>
    private const long LookClockRound = 60L * 60 * 60 * 4;

    /// <summary>The global uniform every shader is given <see cref="PlaySeconds"/> as, which each project's settings declare.</summary>
    public static readonly StringName LookClockUniform = "game_time";

    /// <summary>The seconds every shader was last given by the session; none before it first gave them.</summary>
    private float? _lookClockGiven;

    /// <summary>
    /// Gives every shader the look clock as it is now, where the session last gave it another: asked each update by whatever
    /// shows something drawn by it, a room in play and the title's haze, and by nothing else, so that no other screen does this work.
    /// </summary>
    public void GiveLookClock()
    {
        float now = PlaySeconds;
        if (_lookClockGiven == now)
            return;
        _lookClockGiven = now;
        RenderingServer.GlobalShaderParameterSet(LookClockUniform, now);
    }

    /// <summary>
    /// Whether the update now ending was one of play for the look clock: the room in play was played to its end, its
    /// surroundings moving, or no room is in play.
    /// </summary>
    private bool PlaysLooks() => RoomInPlay is not { } room || (room.WasPlayedOn(UpdateNumber) && !room.HoldsStill(Stopped.Surroundings));

    /// <summary>
    /// Draws the looks of the room in play, and the pages looks draw, for a frame about to be shown, once its updates have been played (#5311): the
    /// loop asks it once a frame, and never where nothing is drawn. A look whose code fails stops play to tell of it, as a
    /// mod's failure in play does. The games shown within its picture draw theirs with it (<see cref="Within"/>).
    /// </summary>
    public void DrawLooks()
    {
        InLooks(static looks => looks.DrawFrame());
        if (PagesShown.Count > 0)
            Guarded(PagesShown, static pages => pages.ForEach(static page => page.DrawPage()));
        foreach (GameSession shown in Within)
            shown.DrawLooks();
    }

    /// <summary>
    /// The games now shown within this one's picture, as a menu shows one: whoever plays one steps it in its own update, puts it
    /// here while it is seen and takes it away after, so that its looks are drawn as this game's are and what goes wrong in them
    /// goes the same way.
    /// </summary>
    public List<GameSession> Within { get; } = [];

    /// <summary>The pages of words on show that the look of a mod's style of the HUD draws (<see cref="Engine.Looks.HudStage.ForPage"/>), each while it is in the tree; none with the game's own styles.</summary>
    internal List<Engine.Looks.HudStage> PagesShown { get; } = [];

    /// <summary>Has the looks of the room in play, where there are any, do <paramref name="act"/>; a failure of a look's mod stops play at the screen that tells of it.</summary>
    /// <param name="act">What is done with the room's looks; it is not done where there is no room, or it has none.</param>
    private void InLooks(Action<Engine.Looks.LookHost> act)
    {
        if (RoomInPlay?.Looks is { } looks)
            Guarded(looks, act);
    }
}
