namespace Engine.Configuration;

/// <summary>
/// The settings the game's <see cref="ConfigurationAttribute"/>s make that a menu has a row for by what they are, listed as
/// the game is built. Text of any kind, what may be none and values by name are not among them: a game shows those itself.
/// </summary>
public static partial class ConfiguredSettings
{
    /// <summary>The settings, in the order of their paths.</summary>
    public static partial IReadOnlyList<ConfiguredSetting> All { get; }

    /// <summary>
    /// Reads every group of settings there is from <paramref name="configuration"/>, so that each value it holds that its
    /// setting cannot be is found out (<see cref="ConfigurationRoot.PassedOver"/>).
    /// </summary>
    /// <param name="configuration">The configuration read.</param>
    public static partial void ReadAll(IConfiguration configuration);

    /// <summary>The setting at <paramref name="path"/>.</summary>
    /// <param name="path">Its page and its name, parted by ':'.</param>
    /// <exception cref="ArgumentException">No property reads a setting of that path.</exception>
    public static ConfiguredSetting At(string path) =>
        All.FirstOrDefault(setting => setting.Path == path) ?? throw new ArgumentException($"No [Configuration] property reads \"{path}\".", nameof(path));
}
