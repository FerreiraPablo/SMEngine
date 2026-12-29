namespace Engine.Filters;

/// <summary>A return from a function.</summary>
public sealed class GlslReturn : GlslStatement
{
    /// <summary>What it returns, once checked converted to what the function returns; null for nothing.</summary>
    public GlslExpr? Value { get; set; }
}
