namespace Engine.Filters;

/// <summary>A for loop, any of whose three parts in parentheses may be left out.</summary>
public sealed class GlslFor : GlslStatement
{
    /// <summary>What is done once before it, a declaration or an expression; null for nothing.</summary>
    public GlslStatement? Initial { get; init; }

    /// <summary>What must hold before each turn, a bool; null for a loop that goes on until it is broken out of.</summary>
    public GlslExpr? Condition { get; set; }

    /// <summary>What is worked out after each turn; null for nothing.</summary>
    public GlslExpr? Step { get; set; }

    /// <summary>What each turn does.</summary>
    public required GlslStatement Body { get; init; }
}
