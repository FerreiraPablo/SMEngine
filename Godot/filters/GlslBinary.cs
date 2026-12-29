namespace Engine.Filters;

/// <summary>An operator with an operand on either side, but one that assigns.</summary>
public sealed class GlslBinary : GlslExpr
{
    /// <summary>The operator's mark, as "*" or "&lt;=".</summary>
    public required string Operator { get; init; }

    /// <summary>The operand before it, once checked converted to what the operator takes.</summary>
    public required GlslExpr Left { get; set; }

    /// <summary>The operand after it, once checked converted to what the operator takes.</summary>
    public required GlslExpr Right { get; set; }
}
