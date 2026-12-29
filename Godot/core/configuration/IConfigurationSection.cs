namespace Engine.Configuration;

/// <summary>A part of the configuration: the values beneath one path, and the value at it.</summary>
public interface IConfigurationSection : IConfiguration
{
    /// <summary>The last name of its path.</summary>
    string Key { get; }

    /// <summary>Its path from the root.</summary>
    string Path { get; }

    /// <summary>The value at its path; null where there is none.</summary>
    string? Value { get; set; }

    /// <summary>
    /// Takes the value at <paramref name="key"/> away, as one its setting cannot be: the setting has its default, as though
    /// none had been set, and the player can be told of it (<see cref="ConfigurationRoot.PassedOver"/>).
    /// </summary>
    /// <param name="key">The setting's name in the section.</param>
    /// <param name="used">What the setting is instead, as the configuration would hold it; null for none.</param>
    /// <param name="why">What is wrong with the value.</param>
    void PassOver(string key, string? used, InvalidDataException why);
}
