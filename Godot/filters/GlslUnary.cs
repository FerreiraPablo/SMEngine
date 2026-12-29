namespace Engine.Filters;

/// <summary>An operator with one operand.</summary>
public sealed class GlslUnary : GlslExpr
{
    /// <summary>The operator's mark: "+", "-", "!", "~", "++" or "--".</summary>
    public required string Operator { get; init; }

    /// <summary>What it is applied to.</summary>
    public required GlslExpr Operand { get; set; }

    /// <summary>Whether it is written after its operand: x++ or x--.</summary>
    public bool After { get; init; }
}
