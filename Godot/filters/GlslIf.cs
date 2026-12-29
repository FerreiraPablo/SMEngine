namespace Engine.Filters;

/// <summary>A branch: if, with its else if it has one.</summary>
public sealed class GlslIf : GlslStatement
{
    /// <summary>What chooses between them, a bool.</summary>
    public required GlslExpr Condition { get; set; }

    /// <summary>What is done when it holds.</summary>
    public required GlslStatement Then { get; init; }

    /// <summary>What is done when it does not; null for a branch with no else.</summary>
    public GlslStatement? Else { get; init; }
}
