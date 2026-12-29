namespace Engine.Filters;

/// <summary>Expressions with commas between them: each evaluated in turn, the last its value.</summary>
public sealed class GlslSequence : GlslExpr
{
    /// <summary>The expressions, in order, two at least.</summary>
    public required List<GlslExpr> Items { get; init; }
}
