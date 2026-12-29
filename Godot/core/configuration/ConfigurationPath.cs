namespace Engine.Configuration;

/// <summary>The keys of the configuration: paths of names parted by ':'.</summary>
public static class ConfigurationPath
{
    /// <summary>What parts one name of a path from the next.</summary>
    public const string KeyDelimiter = ":";

    /// <summary>The path of <paramref name="names"/>, one beneath the other.</summary>
    /// <param name="names">The names, or paths of names, from the root down; an empty one is passed over.</param>
    public static string Combine(params string[] names) => string.Join(KeyDelimiter, names.Where(name => name.Length > 0));

    /// <summary>The last name of <paramref name="path"/>.</summary>
    /// <param name="path">The path; one of a single name is that name.</param>
    public static string GetSectionKey(string path) => path[(path.LastIndexOf(':') + 1)..];
}
