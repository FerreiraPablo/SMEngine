namespace Engine.Mods;

/// <summary>
/// This names a data file, or with <paramref name="within"/> a folder of them, that mods give (#5074): its summary is what the
/// reference says of it, and <paramref name="written"/> the class it is written as; null where the summary says that.
/// </summary>
/// <param name="written">The class the file is written as; null for none.</param>
/// <param name="within">For a folder, what of it the files are, after its name; empty for a file.</param>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class ModFileAttribute(Type? written, string within = "") : Attribute
{
    /// <summary>The class it is written as.</summary>
    public Type? Written { get; } = written;

    /// <summary>For a folder, what of it the files are, after its name.</summary>
    public string Within { get; } = within;
}
