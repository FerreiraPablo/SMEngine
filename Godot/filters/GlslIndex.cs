namespace Engine.Filters;

/// <summary>An element of an array, a component of a vector, or a column of a matrix, by its number.</summary>
public sealed class GlslIndex : GlslExpr
{
    /// <summary>The array, vector or matrix.</summary>
    public required GlslExpr Base { get; set; }

    /// <summary>The number, counted from nought.</summary>
    public required GlslExpr Index { get; set; }
}
