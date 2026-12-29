namespace Engine.Values;

/// <summary>A mod a repository holds: what it is and who made it.</summary>
[Engine.Json.JsonSerializable]
[Engine.Json.JsonTolerant]
public sealed partial class RepositoryModData
{
    /// <summary>Its name, as the MODS page shows it.</summary>
    public string Name { get; set; } = "";

    /// <summary>Who made it; none for a mod that does not say.</summary>
    public string? Author { get; set; }

    /// <summary>What it does, as the page shows it among its details; none for a mod that does not say.</summary>
    public string? Description { get; set; }

    /// <summary>
    /// Its revision: a count raised by one whenever a file of its <c>Release</c> folder changes, which tells the game that
    /// it is an update of the one installed. The project's own are raised by its workflow (<c>.github/workflows/mod-revisions.yml</c>).
    /// None for a repository that does not count its mods' changes, whose mods are never offered as updates.
    /// </summary>
    public int? Revision { get; set; }

    /// <summary>Its options (<see cref="ModManifestData.Options"/>); none for a mod that has none.</summary>
    public List<ModOptionData>? Options { get; set; }

    /// <summary>Its options the game's settings show too (<see cref="ModManifestData.Settings"/>); none for a mod with none.</summary>
    public Dictionary<string, string>? Settings { get; set; }

    /// <summary>Its tags (<see cref="ModManifestData.Tags"/>); none for a mod that gives none.</summary>
    public List<string>? Tags { get; set; }

    /// <summary>
    /// Its preview pictures (<see cref="ModManifestData.Previews"/>), each by its path in its <c>Release</c> folder; none for
    /// a mod that gives none.
    /// </summary>
    public List<string>? Previews { get; set; }

    /// <summary>
    /// The files of its <c>Release</c> folder, each by its path there, with its size in bytes, which its download is measured
    /// against. None for a repository that does not list them, whose folder the game asks GitHub's API for: that answers only
    /// so many requests an hour (#5820). The project's own are written as its mods are published
    /// (<c>.github/workflows/tools/public-sync.py</c>).
    /// </summary>
    public Dictionary<string, long>? Files { get; set; }
}
