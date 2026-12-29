namespace Engine.Filters;

/// <summary>A variable, used by its name.</summary>
public sealed class GlslName : GlslExpr
{
    /// <summary>The name, as written.</summary>
    public required string Name { get; init; }

    /// <summary>The variable it names, once checked.</summary>
    public GlslVariable? Variable { get; set; }
}
