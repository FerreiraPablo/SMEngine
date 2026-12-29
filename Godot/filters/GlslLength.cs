namespace Engine.Filters;

/// <summary>An array's length: a.length().</summary>
public sealed class GlslLength : GlslExpr
{
    /// <summary>What is counted, which must be an array; of an array of arrays, the outermost's elements are.</summary>
    public required GlslExpr Base { get; set; }
}
