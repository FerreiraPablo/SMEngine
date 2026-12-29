using System.Threading;
using System.Threading.Tasks;
using Engine.Core;
using Godot;

namespace Engine.Content;

/// <summary>A mod a GitHub repository offers (<see cref="ModRepository"/>), as its files are there.</summary>
/// <param name="Tree">The git tree of the repository's files at the commit it was found at, through which its folder is found.</param>
/// <param name="Commit">That commit, whose files are downloaded.</param>
/// <param name="Manifest">Its manifest, as installing it writes it: its source the repository, and its revision there.</param>
public sealed record RepositoryMod(string Tree, string Commit, Engine.Values.ModManifestData Manifest)
{
    /// <summary>Its id.</summary>
    public string Id => Manifest.Id;

    /// <summary>
    /// Its files, each by its path in its <c>Release</c> folder, with its size in bytes, as its repository's list gives them
    /// (<see cref="Engine.Values.RepositoryModData.Files"/>); null where the list gives none.
    /// </summary>
    public IReadOnlyDictionary<string, long>? Files { get; init; }

    /// <summary>The repository that offers it, as GitHub writes its name.</summary>
    public string Repository => Manifest.Source ?? throw new InvalidOperationException($"The repository's mod \"{Id}\" names no repository.");

    /// <summary>
    /// Whether it is an update of <paramref name="installed"/>, the mod of its id: whether its revision is later than the one
    /// installed, a mod installed with none taken as at none.
    /// </summary>
    /// <param name="installed">The mod as it is installed now; that it is the same mod is not looked at.</param>
    public bool Updates(InstalledMod installed)
    {
        ArgumentNullException.ThrowIfNull(installed);
        return (Manifest.Revision ?? 0) > (installed.Manifest.Revision ?? 0);
    }
}
