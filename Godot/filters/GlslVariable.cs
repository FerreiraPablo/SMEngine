namespace Engine.Filters;

/// <summary>A variable: its name as declared, its type and where it lives, and the layout it was declared with.</summary>
/// <param name="name">What the shader calls it, which for a uniform is what RetroArch knows it by.</param>
/// <param name="type">What it holds, its array sizes counted in.</param>
/// <param name="storage">Whether it is a function's own, a uniform, a stage's input or output, and so on.</param>
public sealed class GlslVariable(string name, GlslType type, GlslStorage storage)
{
    /// <summary>Its name in the shader as it was read.</summary>
    public string Name { get; } = name;

    /// <summary>Its type, its array sizes with it.</summary>
    public GlslType Type { get; set; } = type;

    /// <summary>Whether it is a function's own, a uniform, a stage's input or output, and so on.</summary>
    public GlslStorage Storage { get; } = storage;

    /// <summary>The location a varying or attribute was declared at, for the slang format's linking by location.</summary>
    public int? Location { get; init; }

    /// <summary>Whether it is declared flat: interpolated by no means.</summary>
    public bool Flat { get; init; }

    /// <summary>What it starts as, for a variable declared at the top level.</summary>
    public GlslExpr? Initial { get; set; }

    /// <summary>The name it is written by in Godot's shader, set as it is written.</summary>
    public string? WrittenAs { get; set; }
}
