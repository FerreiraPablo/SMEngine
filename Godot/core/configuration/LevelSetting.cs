namespace Engine.Configuration;

/// <summary>A setting that is a whole number between two ends.</summary>
/// <param name="Path">Its path.</param>
/// <param name="Read">Reads it from a configuration.</param>
/// <param name="Write">Writes it to one, kept between its ends.</param>
/// <param name="Min">The least it can be.</param>
/// <param name="Max">The most it can be.</param>
/// <param name="Step">How far one step takes it.</param>
public sealed record LevelSetting(string Path, Func<IConfiguration, int> Read, Action<IConfiguration, int> Write, int Min, int Max, int Step) : ConfiguredSetting(Path);
