namespace Engine.Core;

/// <summary>What a folder the player picks holds already, of the saves, the mods and the options (<see cref="ChosenFolder.Holds"/>).</summary>
public enum FolderHolds
{
    /// <summary>No saves, no mods and no options.</summary>
    Nothing,

    /// <summary>The game's own saves, mods or options, kept there before.</summary>
    Ours,

    /// <summary>Another program's, by the name of the saves, the mods or the options, or it is the saves' or the mods' folder itself: it is not to be touched.</summary>
    Others,
}
