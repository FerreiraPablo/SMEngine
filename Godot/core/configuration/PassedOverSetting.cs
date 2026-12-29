namespace Engine.Configuration;

/// <summary>A value the configuration held that its setting cannot be, which was taken away.</summary>
/// <param name="Path">The setting's path.</param>
/// <param name="Value">The value as it was held.</param>
/// <param name="Used">What the setting is instead, its default, as the configuration would hold it; null for none.</param>
public sealed record PassedOverSetting(string Path, string Value, string? Used);
