using Engine.Looks;

namespace Engine.World.Effects;

/// <summary>
/// The parts of the liquids drawn in depth that a look's shader may take in, among the engine's own (<see cref="LookPieces.All"/>), by
/// name in a line such as <c>#include "look:water_body"</c>: the very code the engine's own shaders of them are made of, each with the parts
/// it needs before it. A mod that draws a liquid in the engine's place, as one whose surface moves, draws it by these as the engine does.
/// </summary>
internal static class LiquidParts
{
    /// <summary>Every one of them, by its name.</summary>
    public static IReadOnlyDictionary<string, string> All { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["liquid"] = Taking("time", "beneath") + EffectNoise.WholeNoiseCode + LiquidCode.Code,
        ["liquid_splash"] = Taking("liquid") + LiquidStir.Code,
        ["water_body"] = Taking("liquid_splash") + WaterBody.Code,
        ["hot_liquid"] = Taking("liquid_splash", "solid") + HotLiquidLook.Body,
    };

    /// <summary>The lines that take in the parts <paramref name="names"/> before a part.</summary>
    private static string Taking(params string[] names) => string.Concat(names.Select(static name => $"#include \"{LookPieces.Prefix}{name}\"\n"));
}
