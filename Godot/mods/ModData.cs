using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Engine.Mods;

/// <summary>What the data of a mod's scripted things gives their code.</summary>
internal static class ModData
{
    /// <summary>The number <paramref name="numbers"/> gives as <paramref name="name"/>, in the data file <paramref name="file"/>.</summary>
    /// <param name="numbers">The numbers the file gives, by name; null for a file that gives none.</param>
    /// <param name="name">The number's name.</param>
    /// <param name="file">The data file's path within the assets tree, for what is said where there is no such number.</param>
    /// <exception cref="ArgumentException">They give none.</exception>
    public static double Number(Dictionary<string, double>? numbers, string name, string file) =>
        numbers is not null && numbers.TryGetValue(name, out double number) ? number : throw new ArgumentException($"{file} gives no number \"{name}\".");
}
