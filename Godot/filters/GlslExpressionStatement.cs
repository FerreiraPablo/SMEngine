namespace Engine.Filters;

/// <summary>An expression worked out for what it does, as an assignment or a call; or a lone semicolon.</summary>
public sealed class GlslExpressionStatement : GlslStatement
{
    /// <summary>The expression; null for a lone semicolon.</summary>
    public GlslExpr? Expression { get; set; }
}
