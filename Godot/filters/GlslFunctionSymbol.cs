namespace Engine.Filters;

/// <summary>One of the shader's own functions: its signature and the declaration that defines it.</summary>
/// <param name="name">The name it was declared with, which others with other parameters may have too.</param>
/// <param name="returns">The type it returns, void for nothing.</param>
/// <param name="parameters">The type of each of its parameters, in order.</param>
/// <param name="directions">For each parameter, "in", "out" or "inout".</param>
public sealed class GlslFunctionSymbol(string name, GlslType returns, IReadOnlyList<GlslType> parameters, IReadOnlyList<string> directions)
{
    /// <summary>Its name in the shader as it was read.</summary>
    public string Name { get; } = name;

    /// <summary>The type it returns, void for nothing.</summary>
    public GlslType Returns { get; } = returns;

    /// <summary>The type of each of its parameters, in order.</summary>
    public IReadOnlyList<GlslType> Parameters { get; } = parameters;

    /// <summary>Each parameter's direction: "in", "out" or "inout".</summary>
    public IReadOnlyList<string> Directions { get; } = directions;

    /// <summary>The declaration with its body.</summary>
    public GlslFunction? Definition { get; set; }

    /// <summary>The functions it calls.</summary>
    public HashSet<GlslFunctionSymbol> Calls { get; } = [];

    /// <summary>The variables of the top level it reads or writes itself, which are not uniforms or constants.</summary>
    public HashSet<GlslVariable> Uses { get; } = [];

    /// <summary>The uniforms it reads itself.</summary>
    public HashSet<GlslVariable> UniformsRead { get; } = [];

    /// <summary>The name it is written by in Godot's shader, set as it is written.</summary>
    public string? WrittenAs { get; set; }
}
