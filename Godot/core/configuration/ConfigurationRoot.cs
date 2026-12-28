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

/// <summary>A value the configuration held that its setting cannot be, which was taken away.</summary>
/// <param name="Path">The setting's path.</param>
/// <param name="Value">The value as it was held.</param>
/// <param name="Used">What the setting is instead, its default, as the configuration would hold it; null for none.</param>
public sealed record PassedOverSetting(string Path, string Value, string? Used);

/// <summary>
/// The configuration the player keeps (<see cref="Core.Options.Settings"/>): its values by their paths, read and written
/// where they are kept, so that what is set is saved with the options. What is read as a group of settings is kept until a
/// value is set (<see cref="Keep{T}"/>), each group being a record that does not change.
/// </summary>
public sealed class ConfigurationRoot : IConfiguration
{
    /// <summary>The values by their paths: the options' own dictionary, written to where it is.</summary>
    private readonly Dictionary<string, string> _values;

    /// <summary>The groups of settings read since a value was last set, by their class.</summary>
    private readonly Dictionary<Type, object> _bound = [];

    /// <summary>The values passed over so far, as <see cref="PassedOver"/> gives them.</summary>
    private readonly List<PassedOverSetting> _passedOver = [];

    /// <summary>
    /// The values held that their settings could not be, in the order they were read, each taken away as it was: a value is
    /// found out as its group of settings is first read.
    /// </summary>
    public IReadOnlyList<PassedOverSetting> PassedOver => _passedOver;

    /// <summary>What <see cref="PassedOver"/> gives, and none of it from then on: for telling the player once.</summary>
    internal IReadOnlyList<PassedOverSetting> TakePassedOver()
    {
        PassedOverSetting[] taken = [.. _passedOver];
        _passedOver.Clear();
        return taken;
    }

    /// <summary>
    /// The configuration <paramref name="values"/> keeps. A value kept as it was before the configuration was (its key
    /// and its value as <paramref name="formerly"/> is given them) is kept from then on as <paramref name="formerly"/>
    /// answers, a key and a value, or taken away where it answers none; one it answers as it is stays as it is.
    /// </summary>
    /// <param name="values">The values by their paths, which it reads and writes from then on.</param>
    /// <param name="formerly">Asked of each value once, here; a value already kept where it answers is not written over.</param>
    public ConfigurationRoot(Dictionary<string, string> values, Func<string, string, (string Key, string Value)?> formerly)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(formerly);
        _values = values;
        foreach ((string key, string value) in _values.ToList())
        {
            (string Key, string Value)? now = formerly(key, value);
            if (now == (key, value))
                continue;
            _values.Remove(key);
            if (now is { } moved)
                _values.TryAdd(moved.Key, moved.Value);
        }
    }

    /// <inheritdoc/>
    public string? this[string key]
    {
        get => _values.GetValueOrDefault(key);
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key);
            if (value is null ? !_values.Remove(key) : _values.TryGetValue(key, out string? held) && held == value)
                return;
            if (value is not null)
                _values[key] = value;
            _bound.Clear();
        }
    }

    /// <inheritdoc/>
    public IConfigurationSection GetSection(string key) => new ConfigurationSection(this, key);

    /// <inheritdoc/>
    public IEnumerable<IConfigurationSection> GetChildren() => ChildrenOf("");

    /// <summary>The sections directly beneath <paramref name="path"/>, empty for the root.</summary>
    /// <param name="path">The path from the root.</param>
    internal IEnumerable<IConfigurationSection> ChildrenOf(string path)
    {
        string prefix = path.Length == 0 ? "" : path + ConfigurationPath.KeyDelimiter;
        return _values.Keys
            .Where(key => key.StartsWith(prefix, StringComparison.Ordinal) && key.Length > prefix.Length)
            .Select(key => key[prefix.Length..].Split(':')[0])
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .Select(name => new ConfigurationSection(this, prefix + name))
            .ToList();
    }

    /// <summary>Takes the value at <paramref name="path"/> away, as one its setting cannot be, and logs it.</summary>
    /// <param name="path">The setting's path from the root.</param>
    /// <param name="used">What the setting is instead; null for none.</param>
    /// <param name="why">What is wrong with the value.</param>
    internal void PassOver(string path, string? used, InvalidDataException why)
    {
        string value = this[path] ?? throw new ArgumentException($"No value is held at \"{path}\".", nameof(path));
        Godot.GD.PrintErr($"{why.Message} It is passed over, and the setting is {used ?? "not set"}.");
        _passedOver.Add(new PassedOverSetting(path, value, used));
        this[path] = null;
    }

    /// <summary>The group of type <typeparamref name="T"/> as last read since a value was set; null where it has not been.</summary>
    /// <typeparam name="T">The group's class, which it is kept by.</typeparam>
    internal T? Kept<T>()
        where T : class => _bound.TryGetValue(typeof(T), out object? kept) ? (T)kept : null;

    /// <summary>Keeps <paramref name="group"/>, just read, until a value is set, and gives it back.</summary>
    /// <typeparam name="T">The group's class, which it is kept by.</typeparam>
    /// <param name="group">The group as the values now have it.</param>
    internal T Keep<T>(T group)
        where T : class
    {
        _bound[typeof(T)] = group;
        return group;
    }
}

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
