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
    /// <summary>The scene of what is shown over play. Its root is a <see cref="GameHud"/>. None for a game that shows nothing.</summary>
    [Export]
    public PackedScene? Hud { get; set; }

    /// <summary>Makes what is shown over play, or null when the game shows nothing.</summary>
    /// <exception cref="InvalidOperationException">The scene's root is not a HUD.</exception>
    public virtual GameHud? CreateHud()
    {
        if (Hud is null)
            return null;
        Node root = Hud.Instantiate();
        return root as GameHud
            ?? throw new InvalidOperationException($"The HUD scene's root is a {root.GetType().Name}, not a GameHud.");
    }

    /// <summary>
    /// Makes what keeps how each screen of the room being played lets the view in, for <paramref name="session"/>.
    /// Plainly a <see cref="RoomScrollCells"/>, which keeps the room's own screens and nothing else.
    /// </summary>
    public virtual IScrollCells CreateScrollCells(GameSession session) => new RoomScrollCells();

    /// <summary>
    /// Makes what decides how the sounds and music asked for come to be heard, which may read the game's data from
    /// <paramref name="content"/>. Plainly an <see cref="ImmediateSoundFlow"/>, which lets every sound in at once.
    /// </summary>
    public virtual ISoundFlow CreateSoundFlow(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return new ImmediateSoundFlow(SoundRulesFile.Length == 0 ? null : content.Data<SoundRulesValues>(SoundRulesFile));
    }

    /// <summary>Other mods were laid over the assets: what the game keeps of its own that it read from them is taken up again, and what is shown is shown from them.</summary>
    public virtual void TakeUpMods(GameSession session)
    {
    }

    /// <summary>Adds the session-long services of this game's to a session being made, one of each, in the order they are stepped in.</summary>
    /// <param name="services">The session's services, the engine's own in it already.</param>
    public virtual void AddServices(SessionServices services)
    {
    }

    /// <summary>Makes the session's player.</summary>
    /// <exception cref="InvalidOperationException">No player scene is set, or its root is not a player.</exception>
    public virtual Player CreatePlayer()
    {
        PackedScene scene = PlayerScene ?? throw new InvalidOperationException("The game definition names no player scene.");
        Node root = scene.Instantiate();
        return root as Player
            ?? throw new InvalidOperationException($"The player scene's root is a {root.GetType().Name}, not a Player.");
    }

    /// <summary>
    /// Makes the room whose file is <paramref name="path"/>, as <paramref name="content"/> gives it (<see cref="RoomBuilder"/>).
    /// </summary>
    /// <param name="path">The room's file, by its path in the assets tree.</param>
    /// <param name="content">The library its file and all it names are read from.</param>
    /// <returns>The room, set up from its file and entered by nobody yet.</returns>
    /// <exception cref="ContentException">There is no such file, or it cannot be built.</exception>
    public virtual Room CreateRoom(string path, ContentLibrary content)
    {
        return new RoomBuilder(content, AllPlacedKinds).Build(path);
    }

    /// <summary>What the world's index takes of the room whose file is <paramref name="path"/>, read from the file as <paramref name="content"/> gives it.</summary>
    /// <param name="path">The room's file, by its path in the assets tree; nothing in the room is made.</param>
    /// <param name="content">The library its file is read from.</param>
    /// <exception cref="ContentException">There is no such file, or it cannot be read.</exception>
    public virtual RoomOutline OutlineOf(string path, ContentLibrary content) => RoomOutline.Read(path, content, this);

    /// <summary>
    /// Makes the sequence a new session's random numbers come from. Plainly a <see cref="PlainRandomSequence"/>, the
    /// same numbers every session.
    /// </summary>
    public virtual IRandomSequence CreateRandomSequence() => new PlainRandomSequence(1);

    /// <summary>
    /// Makes the way the player's speed is read against its limits. Plainly one number compared with another
    /// (<see cref="PlainSpeedReadings"/>).
    /// </summary>
    public virtual ISpeedReadings CreateSpeedReadings() => new PlainSpeedReadings();

    /// <summary>
    /// Makes the way the player's body is read for the blocks it is in. Plainly its feet, its middle and its head
    /// (<see cref="PlainBodyReadings"/>).
    /// </summary>
    public virtual IBodyReadings CreateBodyReadings() => new PlainBodyReadings();
}
