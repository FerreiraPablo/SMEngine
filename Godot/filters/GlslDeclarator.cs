namespace Engine.Filters;

/// <summary>One name declared: the sizes of the arrays it is, written after it, and what it starts as.</summary>
public sealed class GlslDeclarator : GlslNode
{
    /// <summary>What the shader calls the variable from here on.</summary>
    public required string Name { get; init; }

    /// <summary>The sizes of the arrays it is, written after its name, outermost first; null for one whose size is not written.</summary>
    public List<GlslExpr?> Sizes { get; init; } = [];

    /// <summary>What it starts as, once checked converted to its type; null for one given nothing.</summary>
    public GlslExpr? Initial { get; set; }

    /// <summary>The variable it declares, once checked.</summary>
    public GlslVariable? Variable { get; set; }
}
