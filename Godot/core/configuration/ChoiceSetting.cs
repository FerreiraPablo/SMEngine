namespace Engine.Configuration;

/// <summary>A setting that is one of a few choices, each by its name.</summary>
/// <param name="Path">Its path.</param>
/// <param name="Read">Reads the name of the one chosen from a configuration.</param>
/// <param name="Write">Writes it to one.</param>
/// <param name="Choices">The names, in the order they are stepped through.</param>
public sealed record ChoiceSetting(string Path, Func<IConfiguration, string> Read, Action<IConfiguration, string> Write, IReadOnlyList<string> Choices) : ConfiguredSetting(Path);
