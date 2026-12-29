namespace Engine.Filters;

/// <summary>An expression: once checked, its type.</summary>
public abstract class GlslExpr : GlslNode
{
    /// <summary>The type of its value; null until it is checked.</summary>
    public GlslType? Type { get; set; }
}
