namespace Engine.Filters;

/// <summary>A choice of two values: a ? b : c.</summary>
public sealed class GlslConditional : GlslExpr
{
    /// <summary>What chooses between them, a bool.</summary>
    public required GlslExpr Condition { get; set; }

    /// <summary>The value when it holds.</summary>
    public required GlslExpr Then { get; set; }

    /// <summary>The value when it does not.</summary>
    public required GlslExpr Else { get; set; }
}
