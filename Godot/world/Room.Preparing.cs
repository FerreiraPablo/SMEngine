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
    /// <summary>The steps of the room's preparation ahead of its setup (<see cref="BeginPreparing"/>) not yet taken, in order.</summary>
    private readonly Queue<Action> _preparing = new();

    /// <summary>
    /// Begins making the room ready ahead of its setup, as a door's passage begins (#4938), for <paramref name="player"/>'s
    /// arrival at <paramref name="entryPoint"/>. Its steps are taken one an update (<see cref="PrepareNext"/>), so that
    /// none of them makes an update long: its version chosen as things stand and its terrain loaded for it, then its
    /// backdrops' pictures loaded. Its setup does whatever of that is left, and loads the terrain again where the version
    /// it chooses then is another.
    /// </summary>
    /// <param name="session">The session the room is to be played in, whose facts choose its version.</param>
    /// <param name="player">The player who is to arrive.</param>
    /// <param name="entryPoint">The name of the exit or the place they are to arrive at, which a condition may ask for.</param>
    public void BeginPreparing(GameSession session, Player player, string entryPoint)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(player);
        _session = session;
        _player = player;
        Entry = new RoomEntry(entryPoint, PixelVelocity.Zero, Facing.Right);
        _terrain = GetChildren().OfType<Terrain>().SingleOrDefault()
            ?? throw new InvalidOperationException($"The room \"{Name}\" must have exactly one Terrain.");
        _preparing.Clear();
        _preparing.Enqueue(PrepareTerrain);
        _preparing.Enqueue(PrepareBackdrops);
    }

    /// <summary>Whether a step of the room's preparation (<see cref="BeginPreparing"/>) is left.</summary>
    internal bool HasMoreToPrepare => _preparing.Count > 0;

    /// <summary>Takes the next step of the room's preparation (<see cref="BeginPreparing"/>), if one is left.</summary>
    public void PrepareNext()
    {
        if (_preparing.TryDequeue(out Action? step))
            step();
    }

    /// <summary>
    /// Chooses the room's version as things stand, and begins loading its terrain for it, its shadows built on a worker
    /// thread: the first part of the load now, and each of the rest a step of its own, ahead of the steps already waiting
    /// (#5187).
    /// </summary>
    private void PrepareTerrain()
    {
        RoomVersion? version = Versions.FirstOrDefault(version => version.When is null || version.When.IsTrue(this));
        Action[] parts = [.. TerrainToLoad(version).LoadAhead(Session.Content), () => (_loadedFor, _terrainLoaded) = (version, true)];
        parts[0]();
        Action[] waiting = [.. _preparing];
        _preparing.Clear();
        foreach (Action step in parts.Skip(1).Concat(waiting))
            _preparing.Enqueue(step);
    }

    /// <summary>
    /// Loads the pictures of those of the room's backdrops that are there as things stand, drawn with its terrain's
    /// graphics: one of another version of the room need have none in these (#5050).
    /// </summary>
    private void PrepareBackdrops()
    {
        ContentLibrary drawnWith = Session.Content.DrawnWith(Terrain.Graphics);
        foreach (Backdrop backdrop in GetChildren().OfType<Backdrop>().Where(backdrop => backdrop.PresentWhen is null || backdrop.PresentWhen.IsTrue(this)))
            backdrop.LoadPictures(drawnWith);
    }

    /// <summary>
    /// Loads the room's terrain whole, in the layout of <paramref name="version"/> where it gives one; one made ready ahead
    /// is loaded in parts instead (<see cref="PrepareTerrain"/>).
    /// </summary>
    private void LoadTerrain(RoomVersion? version) => TerrainToLoad(version).Load(Session.Content);

    /// <summary>The terrain of <paramref name="version"/>, told how the game has its rock told (<see cref="Core.GameDefinition.RockToldBy"/>), ready to load.</summary>
    private Terrain TerrainToLoad(RoomVersion? version)
    {
        Terrain terrain = TerrainFor(version);
        terrain.RockToldBy = Session.Definition.RockToldBy;
        return terrain;
    }

    /// <summary>The room's terrain, given the layout of <paramref name="version"/>, where it names one.</summary>
    /// <param name="version">The version chosen; null for a room with none, whose terrain keeps its own layout.</param>
    private Terrain TerrainFor(RoomVersion? version)
    {
        Terrain terrain = _terrain ?? throw new InvalidOperationException($"The room \"{Name}\" has no terrain.");
        if (version is not null && version.LayoutFile.Length > 0)
            terrain.LayoutFile = version.LayoutFile;
        return terrain;
    }
}
