namespace Engine.Filters;

/// <summary>A while loop, which may take no turn at all.</summary>
public sealed class GlslWhile : GlslStatement
{
    /// <summary>What must hold before each turn, a bool.</summary>
    public required GlslExpr Condition { get; set; }

    /// <summary>What each turn does.</summary>
    public required GlslStatement Body { get; init; }
}
