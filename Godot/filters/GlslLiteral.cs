namespace Engine.Filters;

/// <summary>A value written out: a number, or true or false.</summary>
public sealed class GlslLiteral : GlslExpr
{
    /// <summary>What kind of value it is.</summary>
    public required GlslLiteralKind Kind { get; init; }

    /// <summary>Its value as written, with no suffix: a whole number in decimal, or a fraction.</summary>
    public required string Value { get; init; }
}
