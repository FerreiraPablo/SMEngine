using System.IO.Compression;
using System.Text.RegularExpressions;

namespace Engine.Content;

/// <summary>An option of a mod installed (<see cref="InstalledMods"/>), a part of it the player switches on its own.</summary>
/// <param name="Id">Its id, which names its folder.</param>
/// <param name="Name">Its name, as the mod's page shows it.</param>
/// <param name="Description">What it does; none where the mod does not say.</param>
/// <param name="On">Whether it is switched on.</param>
/// <param name="Folder">Its folder of files, an absolute path.</param>
/// <param name="ChangesPlay">Whether it holds a file that is not only look or sound, and so is not laid while play is held to the game's own.</param>
public sealed record InstalledOption(string Id, string Name, string? Description, bool On, string Folder, bool ChangesPlay)
{
    /// <summary>The tab of the game's settings it asks to be shown on too; none where it is on the mod's page alone.</summary>
    public string? SettingsTab { get; init; }
}
