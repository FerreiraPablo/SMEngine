namespace Engine.Filters;

/// <summary>A case of a switch; with no value, its default.</summary>
public sealed class GlslCase : GlslStatement
{
    /// <summary>The value the case is for; null for the default.</summary>
    public GlslExpr? Value { get; set; }
}
