namespace Engine.Filters;

/// <summary>Values in braces, starting a variable.</summary>
public sealed class GlslInitializerList : GlslExpr
{
    /// <summary>The values, in order, any of which may be values in braces too.</summary>
    public required List<GlslExpr> Items { get; init; }
}
