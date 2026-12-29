namespace Engine.Configuration;

/// <summary>A setting that is on or off.</summary>
/// <param name="Path">Its path.</param>
/// <param name="Read">Reads it from a configuration.</param>
/// <param name="Write">Writes it to one.</param>
public sealed record SwitchSetting(string Path, Func<IConfiguration, bool> Read, Action<IConfiguration, bool> Write) : ConfiguredSetting(Path);
