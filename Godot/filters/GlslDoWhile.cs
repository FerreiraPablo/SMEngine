namespace Engine.Filters;

/// <summary>A do loop, whose first turn is always taken.</summary>
public sealed class GlslDoWhile : GlslStatement
{
    /// <summary>What each turn does.</summary>
    public required GlslStatement Body { get; init; }

    /// <summary>What must hold after a turn for another to follow, a bool.</summary>
    public required GlslExpr Condition { get; set; }
}
