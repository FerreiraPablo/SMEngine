namespace Engine.Configuration;

/// <summary>The section of a configuration at a path.</summary>
/// <param name="root">The configuration it is a section of, which holds its values.</param>
/// <param name="path">Its path from the root.</param>
internal sealed class ConfigurationSection(ConfigurationRoot root, string path) : IConfigurationSection
{
    /// <inheritdoc/>
    public string Key => ConfigurationPath.GetSectionKey(path);

    /// <inheritdoc/>
    public string Path => path;

    /// <inheritdoc/>
    public string? Value
    {
        get => root[path];
        set => root[path] = value;
    }

    /// <inheritdoc/>
    public string? this[string key]
    {
        get => root[ConfigurationPath.Combine(path, key)];
        set => root[ConfigurationPath.Combine(path, key)] = value;
    }

    /// <inheritdoc/>
    public IConfigurationSection GetSection(string key) => new ConfigurationSection(root, ConfigurationPath.Combine(path, key));

    /// <inheritdoc/>
    public IEnumerable<IConfigurationSection> GetChildren() => root.ChildrenOf(path);

    /// <inheritdoc/>
    public void PassOver(string key, string? used, InvalidDataException why) => root.PassOver(ConfigurationPath.Combine(path, key), used, why);
}
