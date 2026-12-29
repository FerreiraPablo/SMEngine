namespace Engine.Configuration;

/// <summary>A setting that a <see cref="ConfigurationAttribute"/> made, as a menu needs it.</summary>
/// <param name="Path">Where it is shown: its page and its name, parted by ':'. Where it is kept is no matter of a menu's.</param>
public abstract record ConfiguredSetting(string Path)
{
    /// <summary>The name of the page it is on.</summary>
    public string Page => Path[..Path.IndexOf(ConfigurationPath.KeyDelimiter, StringComparison.Ordinal)];

    /// <summary>Its own name, the last of its path.</summary>
    public string Name => ConfigurationPath.GetSectionKey(Path);
}
