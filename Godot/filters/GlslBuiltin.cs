namespace Engine.Filters;

/// <summary>One signature of one of GLSL's built-in functions: what it returns, takes, and which of its parameters it writes.</summary>
/// <param name="Name">The function's name, as GLSL has it.</param>
/// <param name="Returns">The type of what it gives back.</param>
/// <param name="Parameters">The type of each of its parameters, in order.</param>
/// <param name="Directions">For each parameter, "out" for one it writes and "in" for one it reads.</param>
public sealed record GlslBuiltin(string Name, GlslType Returns, IReadOnlyList<GlslType> Parameters, IReadOnlyList<string> Directions);
