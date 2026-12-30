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
    /// <summary>Whether the session has been made, so that mods laid now are laid in place of others.</summary>
    private bool _begun;

    /// <summary>What went wrong in a mod as the mods were laid and the player has not been told of; null while nothing has.</summary>
    private ModFailure? _untold;

    /// <summary>
    /// What the player has been told of in the mods as they were laid: a mod set aside for it is set aside again, with no
    /// telling, as the mods are laid again for a switch of another. Forgotten as their files are read again, as what is
    /// wrong then is wrong in the files as they are now.
    /// </summary>
    private readonly HashSet<ModFailure> _told = [];

    /// <summary>
    /// Lays the mods switched on over the assets, whatever game is played, but for the parts that change play while play is
    /// held to the game's own (<see cref="GameDefinition.HoldsPlayToItsOwn"/>). It does so as the session begins, and again
    /// whenever the mods or the hold may have changed. Where that changes what is laid, the words and their font are read
    /// again as next asked. Returns whether it changed what is laid.
    /// </summary>
    /// <remarks>
    /// One that cannot be laid, or lacks what it needs, is left out, and the player told of it as the update ends, unless
    /// told of it already since the mods' files were last read.
    /// </remarks>
    public bool LayMods() => LayMods(filesChanged: false);

    /// <summary>
    /// Lays the mods as <see cref="LayMods()"/> does, their files read again though the folders are those laid already: for
    /// who has just installed or updated a mod, which keeps its folder.
    /// </summary>
    public void LayModsAgain() => LayMods(filesChanged: true);

    /// <summary>
    /// Lays the mods switched on, setting aside each that cannot be laid and laying again without it, until what is left
    /// lies over the assets.
    /// </summary>
    /// <param name="filesChanged">Whether their files are read again though nothing of the mods has changed.</param>
    /// <returns>Whether what is laid changed, or a mod was set aside.</returns>
    private bool LayMods(bool filesChanged)
    {
        bool changed = false, held = Definition.HoldsPlayToItsOwn(this);
        if (filesChanged)
            _told.Clear();
        while (true)
        {
            // Asked on every update of play: nothing is worked out where nothing has changed since.
            if (!filesChanged && _laidFor == (Mods.Changes, held))
                return changed;
            try
            {
                if (Mods.Unfit(Engine.Mods.ModThings.Api) is { } unfit)
                    throw new ModException(unfit);
                changed |= Lay(Mods.Layers(held), filesChanged);
                _laidFor = (Mods.Changes, held);
                return changed;
            }
            catch (Exception exception) when (ModFailure.Of(exception, Mods, Content) is { } failure)
            {
                GD.PrintErr($"The mod \"{failure.Mod}\" is not laid: {exception}");
                Mods.SetAside(failure);
                changed = true;
                if (!_told.Contains(failure))
                    _untold = failure;
            }
        }
    }

    /// <summary>
    /// Reads the mods' files again as they are in their folders now and lays them, their code begun afresh (#4979): for who
    /// makes a mod, to see a change of it with no restart.
    /// </summary>
    public void ReadModsAgain()
    {
        Mods.ReadAgain();
        LayModsAgain();
    }

    /// <summary>Lays the folders <paramref name="layers"/> over the assets, their files read again though they are laid already where <paramref name="filesChanged"/>.</summary>
    /// <param name="layers">The folders of the mods and their options, the first over the rest.</param>
    /// <param name="filesChanged">Whether their files are read again though the folders are those laid already.</param>
    /// <returns>Whether anything was laid; what the session had read of the assets is then let go of.</returns>
    private bool Lay(IReadOnlyList<string> layers, bool filesChanged)
    {
        if (filesChanged)
            Content.LayOverChanged(layers);
        else if (!Content.LayOver(layers))
            return false;
        _text = null;
        _font = null;
        _worldIndex = null;
        lock (_areas)
            _areas.Clear();
        if (layers.Count > 0 && Text.Has("mod_hung"))
            Engine.Mods.HungScript.Words = Text.Get("mod_hung");
        foreach (string layer in layers)
            Engine.Mods.HungScript.Names[layer] = Mods.HolderOf(layer)?.Mod.Manifest.Name ?? layer;
        _player?.Inventory.GoBy(Definition.ReadAbilities(Content));
        (_decisions, _rules) = (null, null);

        // A look's shader that does not compile is its mod's failure as it is laid, not as a room shows it (#5311).
        Engine.Looks.LookShaders.Check(Content, Definition.AllLookPieces);

        // And so is music's, written as notes that cannot be played; what can is played into its frames now, not as it is first heard.
        Content.PlayAllNotes(Definition.MusicFolder);
        if (_layout is { IsAuthored: true })
            _layout = null;

        // As the session begins there is nothing yet that was made from what was laid before.
        if (_begun)
            Definition.TakeUpMods(this);
        return true;
    }

    /// <summary>Sets aside the mod whose control scheme failed as <paramref name="failure"/> says, which <paramref name="exception"/> is, to tell of it.</summary>
    /// <param name="failure">What is wrong, and with which mod.</param>
    /// <param name="exception">What was thrown, which is logged whole.</param>
    private void SetSchemeAside(ModFailure failure, Exception exception)
    {
        GD.PrintErr($"[update {UpdateNumber}] the control scheme of the mod \"{failure.Mod}\" failed: {exception}");
        Mods.SetAside(failure);
        _untold = failure;
        LayMods();
    }

    /// <summary>Does <paramref name="act"/> with <paramref name="looks"/>, which calls them; a failure of a look's mod stops play at the screen that tells of it.</summary>
    /// <typeparam name="T">What holds the looks.</typeparam>
    /// <param name="looks">What <paramref name="act"/> is given, so that it need hold nothing itself.</param>
    /// <param name="act">What calls the looks.</param>
    private void Guarded<T>(T looks, Action<T> act)
    {
        try
        {
            act(looks);
        }
        catch (Exception exception) when (ModFailure.Of(exception, Mods, Content) is { } failure)
        {
            GiveControl(Stop(failure, exception));
        }
    }

    /// <summary>The mode that tells the player of what went wrong in a mod as the mods were laid; null where nothing did, or it was told.</summary>
    private GameMode? TellOfMod()
    {
        ModFailure? untold = _untold;
        _untold = null;
        if (untold is null)
            return null;
        // The others set aside with it are shown on their rows under MODS, and are not told of one by one.
        _told.UnionWith(Mods.AllSetAside);
        _told.Add(untold);
        return Definition.CreateModFailureMode(this, untold);
    }
}
